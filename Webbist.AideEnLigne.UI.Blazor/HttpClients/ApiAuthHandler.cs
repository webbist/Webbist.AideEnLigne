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

using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Options;
using Webbist.AideEnLigne.UI.Blazor.Configuration;

namespace Webbist.AideEnLigne.UI.Blazor.HttpClients;

/// <summary>
/// Ajoute à chaque appel de l'API la clé partagée (<c>X-Api-Key</c>) et l'identifiant du joueur connecté (<c>X-User-Id</c>).
/// </summary>
/// <remarks>
/// L'API n'est joignable que par ce site : la clé prouve l'origine de l'appel, l'identifiant dit au nom de qui il est fait.
/// Hors connexion (retour de l'IdP, validation du cookie), il n'y a pas de joueur et l'en-tête est omis.
/// </remarks>
/// <param name="options">Configuration de l'API.</param>
/// <param name="authentication">Fournisseur de l'état d'authentification du circuit Blazor.</param>
/// <param name="httpContextAccessor">Contexte de la requête HTTP, quand l'appel n'est pas fait dans un circuit.</param>
public sealed class ApiAuthHandler(
    IOptions<ApiOptions> options,
    AuthenticationStateProvider authentication,
    IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    /// <summary>
    /// En-tête portant la clé partagée.
    /// </summary>
    public const string ApiKeyHeader = "X-Api-Key";

    /// <summary>
    /// En-tête portant l'identifiant du joueur connecté.
    /// </summary>
    public const string UserIdHeader = "X-User-Id";

    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Remove(ApiKeyHeader);
        request.Headers.Remove(UserIdHeader);

        request.Headers.Add(ApiKeyHeader, options.Value.Key);

        var userId = await CurrentUserIdAsync();
        if (userId != null)
            request.Headers.Add(UserIdHeader, userId);

        return await base.SendAsync(request, cancellationToken);
    }

    private async Task<string> CurrentUserIdAsync()
    {
        ClaimsPrincipal user;
        try
        {
            user = (await authentication.GetAuthenticationStateAsync()).User;
        }
        catch (InvalidOperationException)
        {
            // Pas de circuit Blazor : la requête HTTP en cours fait foi.
            user = httpContextAccessor.HttpContext?.User;
        }

        var id = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParseExact(id, "D", out var userId) && userId != Guid.Empty ? userId.ToString("D") : null;
    }
}
