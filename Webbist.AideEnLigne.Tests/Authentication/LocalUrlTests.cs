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
