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

namespace Webbist.AideEnLigne.API.Security;

/// <summary>
/// The secret shared with the web site, which is the only legitimate client of this API (section <c>Api</c>).
/// </summary>
public sealed class ApiKeyOptions
{
    /// <summary>
    /// Name of the configuration section.
    /// </summary>
    public const string SectionName = "Api";

    /// <summary>
    /// Minimum length of the key.
    /// </summary>
    public const int MinimumLength = 32;

    /// <summary>
    /// The shared key. Never in the repository: <c>dotnet user-secrets</c>, environment variable or Key Vault.
    /// </summary>
    [Required]
    [MinLength(MinimumLength)]
    public string Key { get; set; } = string.Empty;
}
