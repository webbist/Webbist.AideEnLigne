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

using Webbist.AideEnLigne.UI.Blazor.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Webbist.AideEnLigne.UI.Blazor.Extensions;

/// <summary>
/// Provides helper methods for formatting dates and times.
/// </summary>
public static class DateTimeExtensions
{
    private static readonly IStringLocalizer DefaultLocalizer =
        new ResourceManagerStringLocalizerFactory(
            new OptionsWrapper<LocalizationOptions>(new LocalizationOptions()),
            NullLoggerFactory.Instance
        ).Create(typeof(DateTimeResources));
    
    /// <summary>
    /// Converts a DateTime into a human-readable "time ago" format using the default localizer.
    /// </summary>
    /// <param name="dateTimeUtc">The date and time in UTC to convert.</param>
    /// <returns>A localized string representing the time difference.</returns>
    public static string GetTimeAgo(this DateTime dateTimeUtc)
    {
        return dateTimeUtc.GetTimeAgo(DefaultLocalizer);
    }
    
    /// <summary>
    /// Converts a DateTime into a human-readable "time ago" format.
    /// </summary>
    /// <param name="dateTimeUtc">The date and time to convert.</param>
    /// <param name="localizer">The localization service.</param>
    /// <returns>A localized string representing the time difference.</returns>
    public static string GetTimeAgo(this DateTime dateTimeUtc, IStringLocalizer localizer)
    {
        var timeSpan = DateTime.UtcNow - dateTimeUtc;

        if (timeSpan.TotalSeconds < 60)
        {
            return localizer["TimeAgoJustNow"];
        }
        if (timeSpan.TotalMinutes < 60)
        {
            return string.Format(localizer["TimeAgoMinutes"], (int)timeSpan.TotalMinutes);
        }
        if (timeSpan.TotalHours < 24)
        {
            return string.Format(localizer["TimeAgoHours"], (int)timeSpan.TotalHours);
        }
        if (timeSpan.TotalDays < 30)
        {
            return string.Format(localizer["TimeAgoDays"], (int)timeSpan.TotalDays);
        }
        if (timeSpan.TotalDays < 365)
        {
            return string.Format(localizer["TimeAgoMonths"], (int)(timeSpan.TotalDays / 30));
        }

        return string.Format(localizer["TimeAgoYears"], (int)(timeSpan.TotalDays / 365));
    }
}