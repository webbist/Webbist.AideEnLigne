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

namespace Webbist.AideEnLigne.UI.Blazor.Authentication;

/// <summary>
/// Validation des adresses de retour : seules les adresses locales sont acceptées (S-43, pas d'open redirect).
/// </summary>
public static class LocalUrl
{
    /// <summary>
    /// Retourne l'adresse si elle est locale (chemin absolu de ce site), sinon <c>/</c>.
    /// </summary>
    /// <param name="returnUrl">L'adresse de retour demandée.</param>
    /// <returns>Une adresse locale sûre.</returns>
    public static string OrHome(string returnUrl) => IsLocal(returnUrl) ? returnUrl : "/";

    /// <summary>
    /// Indique si l'adresse est un chemin local : commence par <c>/</c>, sans <c>//</c> ni <c>/\</c> en tête,
    /// sans caractère de contrôle ni barre oblique inverse.
    /// </summary>
    /// <param name="url">L'adresse à valider.</param>
    /// <returns><c>true</c> si l'adresse est locale.</returns>
    public static bool IsLocal(string url)
    {
        if (string.IsNullOrEmpty(url) || url[0] != '/')
            return false;

        if (url.Length > 1 && (url[1] == '/' || url[1] == '\\'))
            return false;

        return !url.Any(c => char.IsControl(c) || c == '\\');
    }
}
