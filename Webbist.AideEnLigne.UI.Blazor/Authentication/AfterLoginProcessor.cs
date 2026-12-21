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
using Microsoft.AspNetCore.Authentication.Cookies;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;
using Webbist.AideEnLigne.UI.Blazor.Models;

namespace Webbist.AideEnLigne.UI.Blazor.Authentication;

/// <summary>
/// Résultat du traitement qui suit le retour de l'IdP.
/// </summary>
/// <param name="Principal">L'identité AEL à connecter, ou <c>null</c> si l'accès est refusé.</param>
public sealed record AfterLoginResult(ClaimsPrincipal Principal)
{
    /// <summary>
    /// Indique si l'accès est accordé.
    /// </summary>
    public bool Succeeded => Principal != null;

    /// <summary>
    /// Refus : joueur non éligible, identité invalide ou service indisponible (fail closed, S-42).
    /// </summary>
    public static AfterLoginResult Denied { get; } = new((ClaimsPrincipal)null);
}

/// <summary>
/// Transforme l'identité reçue de l'IdP (<c>sub</c> et <c>email</c>) en identité AEL : vérifie l'éligibilité,
/// crée ou met à jour le profil local (clé = <c>sub</c>, C13) et construit les claims.
/// </summary>
/// <remarks>
/// Le rôle ne vient jamais de l'IdP ni du produit hôte : <c>user</c> à la création, jamais modifié par la connexion (C4, S-41).
/// Aucun rapprochement par courriel (C13).
/// </remarks>
public sealed class AfterLoginProcessor(
    IClubEligibilityClient eligibility,
    UserHttpClient users,
    ILogger<AfterLoginProcessor> logger)
{
    /// <summary>
    /// Image affichée quand le joueur n'a pas de photo.
    /// </summary>
    public const string DefaultPhoto = "images/photoDefault.jpg";

    /// <summary>
    /// Nom du type de claim portant la photo.
    /// </summary>
    public const string PhotoClaimType = "photo";

    /// <summary>
    /// Nom du type de claim portant le club.
    /// </summary>
    public const string ClubClaimType = "club";

    /// <summary>
    /// Traite le retour de l'IdP.
    /// </summary>
    /// <param name="external">Identité reçue de l'IdP (claims <c>sub</c> et <c>email</c>).</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>L'identité AEL si le joueur est éligible et son profil synchronisé ; sinon un refus.</returns>
    public async Task<AfterLoginResult> ProcessAsync(ClaimsPrincipal external, CancellationToken cancellationToken = default)
    {
        var sub = external?.FindFirst("sub")?.Value;
        var email = external?.FindFirst("email")?.Value;

        if (!Guid.TryParseExact(sub, "D", out var userId) || userId == Guid.Empty)
        {
            logger.LogWarning("Connexion refusée : le claim sub n'est pas un GUID valide.");
            return AfterLoginResult.Denied;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            logger.LogWarning("Connexion refusée : claim email absent pour {UserId}.", userId);
            return AfterLoginResult.Denied;
        }

        var club = await eligibility.CheckAsync(userId, cancellationToken);
        if (!club.IsEligible)
        {
            logger.LogInformation("Connexion refusée : {UserId} n'est pas éligible.", userId);
            return AfterLoginResult.Denied;
        }

        UserViewModel existing;
        try
        {
            existing = await users.FindUserByIdAsync(userId);
        }
        catch (Exception e) when (e is HttpRequestException or NotSupportedException or System.Text.Json.JsonException)
        {
            // L'exception (code HTTP ou cause réseau) est nécessaire pour distinguer API injoignable, 401/403 et 500.
            logger.LogError(e, "Connexion refusée : recherche du profil impossible pour {UserId} ({ErrorType}, StatusCode={StatusCode}).", userId, e.GetType().Name, (e as HttpRequestException)?.StatusCode);
            return AfterLoginResult.Denied;
        }

        Role role;
        if (existing == null)
        {
            var created = await users.CreateUser(new UserApiRequest
            {
                Id = userId,
                Firstname = club.FirstName,
                Lastname = club.LastName,
                Email = email,
                Photo = club.PhotoUrl,
                Club = club.ClubName,
                Microsite = club.MicrositeUrl
            });
            if (!created)
            {
                logger.LogError("Connexion refusée : création du profil impossible pour {UserId}.", userId);
                return AfterLoginResult.Denied;
            }

            role = Role.User;
        }
        else
        {
            var updated = await users.UpdateUserProfileAsync(new UserProfileApiRequest
            {
                Id = userId,
                Firstname = club.FirstName,
                Lastname = club.LastName,
                Email = email,
                Photo = club.PhotoUrl,
                Club = club.ClubName,
                Microsite = club.MicrositeUrl
            });
            if (!updated)
            {
                // Le club pilote la visibilité des questions : un profil périmé n'est pas acceptable.
                logger.LogError("Connexion refusée : mise à jour du profil impossible pour {UserId}.", userId);
                return AfterLoginResult.Denied;
            }

            role = existing.Role;
        }

        return new AfterLoginResult(BuildPrincipal(userId, club, email, role));
    }

    private static ClaimsPrincipal BuildPrincipal(Guid userId, ClubEligibilityResult club, string email, Role role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString("D")),
            new(ClaimTypes.GivenName, $"{club.FirstName} {club.LastName}".Trim()),
            new(ClaimTypes.Email, email),
            new(PhotoClaimType, !string.IsNullOrWhiteSpace(club.PhotoUrl) ? club.PhotoUrl : DefaultPhoto),
            new(ClubClaimType, club.ClubName),
                };

                claims.AddRange(RolesFor(role).Select(r => new Claim(ClaimTypes.Role, r)));

                return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
            }

            /// <summary>
            /// Noms de rôle portés par l'identité : un administrateur est aussi un utilisateur.
            /// </summary>
            internal static IEnumerable<string> RolesFor(Role role)
            {
                yield return role.ToString();
                if (role == Role.Admin)
                    yield return Role.User.ToString();
            }
}
