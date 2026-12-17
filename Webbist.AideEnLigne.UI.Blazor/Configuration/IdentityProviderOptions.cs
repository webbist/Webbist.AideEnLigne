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

using System.ComponentModel.DataAnnotations;

namespace Webbist.AideEnLigne.UI.Blazor.Configuration;

/// <summary>
/// Configuration du client OIDC d'AEL face à l'IdP (section <c>IdentityProvider</c>).
/// </summary>
public sealed class IdentityProviderOptions
{
    /// <summary>
    /// Nom de la section de configuration.
    /// </summary>
    public const string SectionName = "IdentityProvider";

    /// <summary>
    /// URL de l'IdP (l'émetteur, sans barre finale).
    /// </summary>
    [Required]
    public string Authority { get; set; }

    /// <summary>
    /// Identifiant du client OIDC de la plateforme (par exemple <c>aide-en-ligne-tennis</c>).
    /// </summary>
    [Required]
    public string ClientId { get; set; }

    /// <summary>
    /// Secret du client confidentiel. Jamais dans le dépôt : <c>dotnet user-secrets</c>, App Service ou Key Vault (S-63).
    /// </summary>
    [Required]
    public string ClientSecret { get; set; }
}
