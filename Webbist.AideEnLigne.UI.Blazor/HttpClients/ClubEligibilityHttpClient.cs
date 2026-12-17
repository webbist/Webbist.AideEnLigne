// Copyright (C) 2025 Webbist
//
// This program is free software; you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation; version 2 of the License.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program; if not, see <https://www.gnu.org/licenses/old-licenses/gpl-2.0.html>.

using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Webbist.AideEnLigne.UI.Blazor.Configuration;
using Webbist.AideEnLigne.UI.Blazor.Models;
using Microsoft.Extensions.Options;

namespace Webbist.AideEnLigne.UI.Blazor.HttpClients;

/// <summary>
/// Vérifie l'éligibilité club d'un joueur auprès de l'API du produit.
/// </summary>
public interface IClubEligibilityClient
{
    /// <summary>
    /// Interroge l'API d'éligibilité. Ne lève jamais d'exception : tout échec est un refus (S-42).
    /// </summary>
    /// <param name="userId">Identifiant du joueur (<c>sub</c>).</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Un résultat éligible seulement sur <c>200</c> avec le contenu attendu.</returns>
    Task<ClubEligibilityResult> CheckAsync(Guid userId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Client HTTP de l'API d'éligibilité : <c>GET {EligibilityApiUrl}/{userId}</c> avec <c>X-Api-Key</c> (spec 4.2).
/// </summary>
/// <remarks>
/// <c>200</c> avec le contenu attendu : éligible. <c>404</c> (non éligible), <c>401</c>, délai dépassé, erreur réseau
/// ou toute autre réponse : non éligible (fail closed, S-42). La clé n'est jamais journalisée (S-04).
/// </remarks>
public sealed class ClubEligibilityHttpClient(
    HttpClient http,
    IOptions<ProductApiOptions> options,
    ILogger<ClubEligibilityHttpClient> logger) : IClubEligibilityClient
{
    /// <summary>
    /// Délai maximal d'un appel à l'API du produit.
    /// </summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private const int MaxNameLength = 100;
    private const int MaxUrlLength = 255;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <inheritdoc/>
    public async Task<ClubEligibilityResult> CheckAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var settings = options.Value;
            var url = $"{settings.EligibilityApiUrl.TrimEnd('/')}/{userId:D}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("X-Api-Key", settings.EligibilityApiKey);
            request.Headers.Accept.ParseAdd("application/json");

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(Timeout);

            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                    logger.LogInformation("Joueur {UserId} non éligible.", userId);
                else
                    logger.LogWarning("L'API d'éligibilité a répondu {StatusCode} pour {UserId}.", (int)response.StatusCode, userId);
                return ClubEligibilityResult.NotEligible;
            }

            var content = await response.Content.ReadFromJsonAsync<EligibilityPayload>(JsonOptions, timeout.Token);
            var result = Validate(content);
            if (!result.IsEligible)
                logger.LogWarning("Réponse d'éligibilité invalide pour {UserId}.", userId);
            return result;
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException
                                      or JsonException or NotSupportedException or InvalidOperationException)
        {
            // Seul le type de l'exception est journalisé : le message peut contenir l'URL.
            logger.LogWarning("Vérification d'éligibilité impossible pour {UserId} : {ErrorType}.", userId, e.GetType().Name);
            return ClubEligibilityResult.NotEligible;
        }
    }

    private static ClubEligibilityResult Validate(EligibilityPayload content)
    {
        if (content == null
            || string.IsNullOrWhiteSpace(content.ClubName)
            || content.ClubName.Length > MaxNameLength
            || (content.FirstName?.Length ?? 0) > MaxNameLength
            || (content.LastName?.Length ?? 0) > MaxNameLength
            || !IsHttpsUrl(content.MicrositeUrl))
            return ClubEligibilityResult.NotEligible;

        var photoUrl = IsHttpsUrl(content.PhotoUrl) ? content.PhotoUrl : null;

        return new ClubEligibilityResult(true, content.FirstName ?? string.Empty, content.LastName ?? string.Empty,
            content.ClubName, content.MicrositeUrl, photoUrl);
    }

    private static bool IsHttpsUrl(string value)
        => value is { Length: > 0 and <= MaxUrlLength }
           && Uri.TryCreate(value, UriKind.Absolute, out var uri)
           && uri.Scheme == Uri.UriSchemeHttps;

    private sealed class EligibilityPayload
    {
        [JsonPropertyName("firstName")] public string FirstName { get; set; }
        [JsonPropertyName("lastName")] public string LastName { get; set; }
        [JsonPropertyName("clubName")] public string ClubName { get; set; }
        [JsonPropertyName("micrositeUrl")] public string MicrositeUrl { get; set; }
        [JsonPropertyName("photoUrl")] public string PhotoUrl { get; set; }
    }
}
