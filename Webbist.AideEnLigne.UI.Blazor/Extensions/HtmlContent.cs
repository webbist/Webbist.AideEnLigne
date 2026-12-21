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

using AngleSharp.Html.Dom;
using Ganss.Xss;
using Microsoft.AspNetCore.Components;

namespace Webbist.AideEnLigne.UI.Blazor.Extensions;

/// <summary>
/// Displays user-written rich text safely.
/// </summary>
/// <remarks>
/// Same allow-list as <c>ContentSanitizer</c> in the Services project, which cleans content when it is saved.
/// Cleaning again here also covers content stored before that sanitization existed. Keep both lists identical.
/// </remarks>
public static class HtmlContent
{
    private static readonly string[] Tags =
    [
        "p", "br", "div", "span", "b", "strong", "i", "em", "u", "s", "strike", "del",
        "ul", "ol", "li", "blockquote", "a", "font"
    ];

    private static readonly string[] Attributes = ["style", "href", "color"];

    private static readonly string[] CssProperties = ["color", "background-color", "text-align"];

    private static readonly string[] Schemes = ["http", "https", "mailto"];

    /// <summary>
    /// Cleans the HTML so that only basic formatting remains.
    /// </summary>
    /// <param name="html">The stored HTML.</param>
    /// <returns>Safe HTML; an empty string if <paramref name="html"/> is <c>null</c> or empty.</returns>
    public static string Sanitize(string html)
    {
        if (string.IsNullOrEmpty(html))
            return string.Empty;

        // HtmlSanitizer n'est pas thread-safe : une instance par appel.
        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedTags.Clear();
        sanitizer.AllowedTags.UnionWith(Tags);
        sanitizer.AllowedAttributes.Clear();
        sanitizer.AllowedAttributes.UnionWith(Attributes);
        sanitizer.AllowedCssProperties.Clear();
        sanitizer.AllowedCssProperties.UnionWith(CssProperties);
        sanitizer.AllowedSchemes.Clear();
        sanitizer.AllowedSchemes.UnionWith(Schemes);

        sanitizer.PostProcessNode += (_, e) =>
        {
            if (e.Node is IHtmlAnchorElement anchor)
            {
                anchor.SetAttribute("rel", "noopener noreferrer");
                anchor.SetAttribute("target", "_blank");
            }
        };

        return sanitizer.Sanitize(html);
    }

    /// <summary>
    /// Cleans the HTML and returns it as markup ready to render.
    /// </summary>
    /// <param name="html">The stored HTML.</param>
    /// <returns>A <see cref="MarkupString"/> that cannot carry a script.</returns>
    public static MarkupString ToSafeMarkup(this string html) => new(Sanitize(html));
}
