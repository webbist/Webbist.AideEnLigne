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

using Webbist.AideEnLigne.UI.Blazor.Components.Enums;
using Webbist.AideEnLigne.UI.Blazor.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Webbist.AideEnLigne.UI.Blazor.Extensions;

/// <summary>
/// Provides helper methods for localizing question visibility.
/// </summary>
public static class QuestionVisibilityExtensions
{
    private static readonly IStringLocalizer DefaultLocalizer =
        new ResourceManagerStringLocalizerFactory(
            new OptionsWrapper<LocalizationOptions>(new LocalizationOptions()),
            NullLoggerFactory.Instance
        ).Create(typeof(QuestionVisibilityResources));
    
    /// <summary>
    /// Converts a question visibility enum into a localized label using the default localizer.
    /// </summary>
    /// <param name="visibility">The visibility enum to be localized.</param>
    /// <returns>A localized string representing the visibility.</returns>
    public static string ToVisibilityLocalizedLabel(this QuestionVisibility visibility)
    {
        return visibility.ToVisibilityLocalizedLabel(DefaultLocalizer);
    }
    
    /// <summary>
    /// Converts a question visibility enum into a localized label using the provided localizer.
    /// </summary>
    /// <param name="visibility">The visibility enum to be localized.</param>
    /// <param name="localizer">The localization service.</param>
    /// <returns>A localized string representing the visibility.</returns>
    public static string ToVisibilityLocalizedLabel(this QuestionVisibility visibility, IStringLocalizer localizer)
    {
        return visibility switch
        {
            QuestionVisibility.Public => localizer["VisibilityPublic"],
            QuestionVisibility.Private => localizer["VisibilityPrivate"],
            _ => visibility.ToString()
        };
    }
}