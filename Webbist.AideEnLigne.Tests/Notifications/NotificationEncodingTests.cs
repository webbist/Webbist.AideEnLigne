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

using Webbist.AideEnLigne.Services.Notifications;
using Webbist.AideEnLigne.Services.Security;

namespace Webbist.AideEnLigne.Tests.Notifications;

[TestClass]
public class NotificationEncodingTests
{
    [TestMethod]
    public void Html_EncodesMarkupInUserValues()
    {
        var encoded = Notification.Html("<img src=x onerror=alert(1)> & \"Zoé\"");

        Assert.DoesNotContain("<", encoded);
        Assert.Contains("&lt;img", encoded);
        Assert.Contains("&amp;", encoded);
    }

    [TestMethod]
    public void Html_NullGivesEmpty()
    {
        Assert.AreEqual(string.Empty, Notification.Html(null));
    }

    [TestMethod]
    public void Excerpt_NeverContainsMarkup()
    {
        var excerpt = Notification.Excerpt("<p>Bonjour <b>tous</b></p><script>alert(1)</script><a href=\"javascript:x\">lien</a>");

        Assert.DoesNotContain("<", excerpt);
        Assert.DoesNotContain(">", excerpt);
        Assert.Contains("Bonjour tous", excerpt);
    }

    [TestMethod]
    public void Excerpt_EncodesEscapedMarkupAgain()
    {
        var excerpt = Notification.Excerpt("<p>&lt;script&gt;alert(1)&lt;/script&gt;</p>");

        Assert.DoesNotContain("<script", excerpt);
        Assert.Contains("&lt;script&gt;", excerpt);
    }

    [TestMethod]
    public void ToExcerpt_SeparatesBlocksAndTruncates()
    {
        Assert.AreEqual("un deux", ContentSanitizer.ToExcerpt("<p>un</p><p>deux</p>", 100));
        Assert.AreEqual("abc…", ContentSanitizer.ToExcerpt("<p>abcdefgh</p>", 3));
        Assert.AreEqual(string.Empty, ContentSanitizer.ToExcerpt(null, 10));
    }
}
