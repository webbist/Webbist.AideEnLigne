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

namespace Webbist.AideEnLigne.UI.Blazor.Models;

/// <summary>
/// Résultat de la vérification d'éligibilité d'un joueur auprès de l'API du produit.
/// </summary>
/// <param name="IsEligible">Vrai seulement si l'API a répondu <c>200</c> avec le contenu attendu.</param>
/// <param name="FirstName">Prénom du joueur.</param>
/// <param name="LastName">Nom du joueur.</param>
/// <param name="ClubName">Nom du club.</param>
/// <param name="MicrositeUrl">URL absolue HTTPS du microsite du club.</param>
/// <param name="PhotoUrl">URL absolue HTTPS de la photo, ou <c>null</c>.</param>
public sealed record ClubEligibilityResult(
    bool IsEligible,
    string FirstName,
    string LastName,
    string ClubName,
    string MicrositeUrl,
    string PhotoUrl)
{
    /// <summary>
    /// Résultat par défaut : refus (fail closed, S-42).
    /// </summary>
    public static ClubEligibilityResult NotEligible { get; } = new(false, null, null, null, null, null);
}
