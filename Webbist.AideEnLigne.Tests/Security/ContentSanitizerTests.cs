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

using Webbist.AideEnLigne.Services.Security;
using Webbist.AideEnLigne.UI.Blazor.Extensions;

namespace Webbist.AideEnLigne.Tests.Security;

[TestClass]
public class ContentSanitizerTests
{
    public static IEnumerable<object[]> Attacks =>
    [
        ["<script>alert(1)</script>texte"],
        ["<img src=x onerror=alert(1)>"],
        ["<a href=\"javascript:alert(1)\">clic</a>"],
        ["<a href=\"  JaVaScRiPt:alert(1)\">clic</a>"],
        ["<div onclick=\"alert(1)\">texte</div>"],
        ["<iframe src=\"https://evil.example\"></iframe>"],
        ["<svg onload=alert(1)></svg>"],
        ["<p style=\"background:url(javascript:alert(1))\">texte</p>"],
        ["<b onmouseover=alert(1)>gras</b>"],
        ["<form action=\"https://evil.example\"><input></form>"],
        ["<style>body{display:none}</style>texte"],
        ["<object data=\"x\"></object><embed src=\"x\">"]
    ];

    [TestMethod]
    [DynamicData(nameof(Attacks))]
    public void Attacks_AreNeutralized_OnSaveAndOnDisplay(string attack)
    {
        foreach (var cleaned in new[] { ContentSanitizer.Sanitize(attack), HtmlContent.Sanitize(attack) })
        {
            Assert.DoesNotContain("<script", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("onerror", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("onclick", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("onload", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("onmouseover", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("javascript:", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<iframe", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<svg", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<img", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<form", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<style", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<object", cleaned, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<embed", cleaned, StringComparison.OrdinalIgnoreCase);
        }
    }

    [TestMethod]
    public void EditorFormatting_IsPreserved()
    {
        const string html = "<p>Un <b>gras</b>, <i>italique</i>, <u>souligné</u>, <s>barré</s> et <font color=\"#ff0000\">rouge</font>.</p>" +
                            "<div><span style=\"color: red; background-color: yellow; text-align: center\">style</span></div><ul><li>item</li></ul><br>";

        var cleaned = ContentSanitizer.Sanitize(html);

        foreach (var expected in new[] { "<b>gras</b>", "<i>italique</i>", "<u>souligné</u>", "<s>barré</s>", "<font color=\"#ff0000\">rouge</font>", "<li>item</li>" })
            Assert.Contains(expected, cleaned);
        Assert.Contains("color: rgba(255, 0, 0, 1)", cleaned);
        Assert.Contains("background-color: rgba(255, 255, 0, 1)", cleaned);
    }

    [TestMethod]
    public void DisallowedCssProperties_AreRemoved()
    {
        var cleaned = ContentSanitizer.Sanitize("<span style=\"position:fixed; top:0; color:red\">x</span>");

        Assert.DoesNotContain("position", cleaned);
        Assert.Contains("color: rgba(255, 0, 0, 1)", cleaned);
    }

    [TestMethod]
    public void Links_KeepHttpAndAreOpenedSafely()
    {
        var cleaned = ContentSanitizer.Sanitize("<a href=\"https://club.example/page\">lien</a>");

        Assert.Contains("href=\"https://club.example/page\"", cleaned);
        Assert.Contains("rel=\"noopener noreferrer\"", cleaned);
        Assert.Contains("target=\"_blank\"", cleaned);
    }

    [TestMethod]
    public void PlainTextWithEntities_IsKept()
    {
        Assert.AreEqual("Tom &amp; Jerry &lt;3", ContentSanitizer.Sanitize("Tom &amp; Jerry &lt;3"));
    }

    [TestMethod]
    public void NullOrEmpty_GivesAnEmptyString()
    {
        Assert.AreEqual(string.Empty, ContentSanitizer.Sanitize(null));
        Assert.AreEqual(string.Empty, ContentSanitizer.Sanitize(""));
        Assert.AreEqual(string.Empty, HtmlContent.Sanitize(null));
    }

    [TestMethod]
    [DynamicData(nameof(Attacks))]
    public void ServicesAndUiAllowLists_GiveTheSameResult(string html)
    {
        Assert.AreEqual(ContentSanitizer.Sanitize(html), HtmlContent.Sanitize(html));
    }

    [TestMethod]
    public void ServicesAndUiAllowLists_GiveTheSameResult_OnEditorContent()
    {
        const string html = "<p>Un <b>gras</b> <font color=\"#f00\">rouge</font> <a href=\"https://x.example\">lien</a> <span style=\"color:red;position:fixed\">s</span></p>";

        Assert.AreEqual(ContentSanitizer.Sanitize(html), HtmlContent.Sanitize(html));
    }
}
