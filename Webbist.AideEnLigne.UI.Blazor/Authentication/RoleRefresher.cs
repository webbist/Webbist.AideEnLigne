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

using System.Collections.Concurrent;
using System.Security.Claims;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;
using Webbist.AideEnLigne.UI.Blazor.Models;

namespace Webbist.AideEnLigne.UI.Blazor.Authentication;

/// <summary>
/// Resynchronise le rôle du cookie d'authentification avec la base : un rôle modifié en base
/// s'applique sans attendre une nouvelle connexion.
/// </summary>
public sealed class RoleRefresher(TimeProvider clock)
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(2);

    private readonly ConcurrentDictionary<Guid, (Role Role, DateTimeOffset At)> _cache = new();

    /// <summary>
    /// Retourne une identité dont les rôles reflètent la base, ou <c>null</c> si rien ne change
    /// (rôle identique, utilisateur introuvable ou API injoignable : on ne bloque jamais l'utilisateur).
    /// </summary>
    /// <param name="principal">L'identité issue du cookie.</param>
    /// <param name="users">Le client d'accès aux utilisateurs.</param>
    public async Task<ClaimsPrincipal> RefreshAsync(ClaimsPrincipal principal, UserHttpClient users)
    {
        if (!Guid.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId))
            return null;

        var cookieIsAdmin = principal.IsInRole(nameof(Role.Admin));

        var now = clock.GetUtcNow();
        if (!_cache.TryGetValue(userId, out var cached) || now - cached.At > CacheDuration)
        {
            // Échec ou utilisateur introuvable : on garde le rôle du cookie, sans réinterroger l'API à chaque requête.
            var user = await users.GetUserByIdAsync(userId);
            cached = (user?.Role ?? (cookieIsAdmin ? Role.Admin : Role.User), now);
            _cache[userId] = cached;
        }

        if (cookieIsAdmin == (cached.Role == Role.Admin))
            return null;

        var identity = new ClaimsIdentity(
            principal.Claims.Where(c => c.Type != ClaimTypes.Role),
            principal.Identity?.AuthenticationType);

        foreach (var role in AfterLoginProcessor.RolesFor(cached.Role))
            identity.AddClaim(new Claim(ClaimTypes.Role, role));

        return new ClaimsPrincipal(identity);
    }
}
