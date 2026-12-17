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

using Webbist.AideEnLigne.UI.Blazor.Authentication;

namespace Webbist.AideEnLigne.Tests.Authentication;

[TestClass]
public class LocalUrlTests
{
    [TestMethod]
    [DataRow("/")]
    [DataRow("/question/123")]
    [DataRow("/profile?tab=1")]
    public void IsLocal_AcceptsLocalPaths(string url) => Assert.IsTrue(LocalUrl.IsLocal(url));

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("https://evil.example/")]
    [DataRow("//evil.example/")]
    [DataRow("/\\evil.example")]
    [DataRow("/a\\b")]
    [DataRow("javascript:alert(1)")]
    [DataRow("question/1")]
    [DataRow("/a\nb")]
    public void IsLocal_RejectsEverythingElse(string url) => Assert.IsFalse(LocalUrl.IsLocal(url));

    [TestMethod]
    public void OrHome_FallsBackToRoot()
    {
        Assert.AreEqual("/", LocalUrl.OrHome("//evil.example"));
        Assert.AreEqual("/question/1", LocalUrl.OrHome("/question/1"));
    }
}
