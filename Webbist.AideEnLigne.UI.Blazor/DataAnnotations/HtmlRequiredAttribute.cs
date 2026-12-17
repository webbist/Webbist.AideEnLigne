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
using System.Text.RegularExpressions;

namespace Webbist.AideEnLigne.UI.Blazor.DataAnnotations;

public class HtmlRequiredAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        var html = value as string;
        if (string.IsNullOrWhiteSpace(html)) return false;

        var withoutTags = Regex.Replace(html, "<.*?>", string.Empty);
        var decoded = System.Net.WebUtility.HtmlDecode(withoutTags);
        var cleaned = decoded.Replace("&nbsp;", string.Empty).Trim();

        return !string.IsNullOrWhiteSpace(cleaned);
    }
}