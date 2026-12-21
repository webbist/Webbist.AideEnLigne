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
using System.Net;
using System.Text.RegularExpressions;

namespace Webbist.AideEnLigne.Services.Security
{
    /// <summary>
    /// Cleans the rich text written in the editor: only basic formatting survives, so stored content can never carry a script.
    /// </summary>
    /// <remarks>
    /// The same allow-list is applied by the UI when it displays content (<c>HtmlContent</c> in the UI project),
    /// which also covers content stored before this sanitization existed. Keep both lists identical.
    /// </remarks>
    public static partial class ContentSanitizer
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
        /// Removes everything that is not basic formatting (scripts, event handlers, <c>javascript:</c> links, images, frames…).
        /// </summary>
        /// <param name="html">The HTML submitted by a user.</param>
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
        /// Extracts the readable text of a rich-text content, shortened to <paramref name="maxLength"/> characters.
        /// </summary>
        /// <param name="html">The stored content.</param>
        /// <param name="maxLength">Maximum length of the text, an ellipsis is appended when it is cut.</param>
        /// <returns>Plain, decoded text (not HTML): encode it before inserting it in a message.</returns>
        public static string ToExcerpt(string html, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            var spaced = BlockBoundary().Replace(html, " ");

            var sanitizer = new HtmlSanitizer();
            sanitizer.AllowedTags.Clear();
            sanitizer.AllowedAttributes.Clear();
            sanitizer.KeepChildNodes = true;

            var text = WebUtility.HtmlDecode(sanitizer.Sanitize(spaced));
            text = Whitespace().Replace(text, " ").Trim();

            return text.Length <= maxLength ? text : text[..maxLength].TrimEnd() + "…";
        }

        [GeneratedRegex(@"<\s*(br|/p|/div|/li|/blockquote)\b[^>]*>", RegexOptions.IgnoreCase)]
        private static partial Regex BlockBoundary();

        [GeneratedRegex(@"\s+")]
        private static partial Regex Whitespace();
    }
}
