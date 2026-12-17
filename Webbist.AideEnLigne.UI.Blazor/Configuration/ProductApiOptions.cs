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
/// Configuration de l'API d'éligibilité du produit hôte (section <c>ProductApi</c>).
/// </summary>
public sealed class ProductApiOptions
{
    /// <summary>
    /// Nom de la section de configuration.
    /// </summary>
    public const string SectionName = "ProductApi";

    /// <summary>
    /// URL du service d'éligibilité, sans l'identifiant du joueur.
    /// </summary>
    [Required]
    public string EligibilityApiUrl { get; set; }

    /// <summary>
    /// Clé d'API envoyée dans l'en-tête <c>X-Api-Key</c>. Jamais dans le dépôt (S-63).
    /// </summary>
    [Required]
    public string EligibilityApiKey { get; set; }
}
