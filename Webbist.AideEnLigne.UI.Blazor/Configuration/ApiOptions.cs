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
/// Configuration de l'accès à l'API d'AEL (section <c>Api</c>).
/// </summary>
public sealed class ApiOptions
{
    /// <summary>
    /// Nom de la section de configuration.
    /// </summary>
    public const string SectionName = "Api";

    /// <summary>
    /// Longueur minimale de la clé.
    /// </summary>
    public const int MinimumKeyLength = 32;

    /// <summary>
    /// Adresse de l'API.
    /// </summary>
    [Required]
    public string BaseUrl { get; set; }

    /// <summary>
    /// Clé partagée avec l'API, qui refuse toute requête sans elle. Jamais dans le dépôt : <c>dotnet user-secrets</c>,
    /// variable d'environnement ou Key Vault.
    /// </summary>
    [Required]
    [MinLength(MinimumKeyLength)]
    public string Key { get; set; }
}
