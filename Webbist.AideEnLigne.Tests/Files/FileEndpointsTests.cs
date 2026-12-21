using Webbist.AideEnLigne.UI.Blazor.Hosting;
using Webbist.AideEnLigne.UI.Blazor.Routing;

namespace Webbist.AideEnLigne.Tests.Files;

[TestClass]
public class FileEndpointsTests
{
    [TestMethod]
    [DataRow("3f2504e0-4f89-11d3-9a0c-0305e82c3301.pdf")]
    [DataRow("3F2504E0-4F89-11D3-9A0C-0305E82C3301.jpeg")]
    public void StoredName_IsPlausible(string name) => Assert.IsTrue(FileEndpoints.IsPlausibleName(name));

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("../appsettings.json")]
    [DataRow("..\\secret.pdf")]
    [DataRow("a.pdf")]
    [DataRow("3f2504e0-4f89-11d3-9a0c-0305e82c3301.pdf\n")]
    [DataRow("3f2504e0-4f89-11d3-9a0c-0305e82c3301/../x.pdf")]
    public void OtherName_IsNotPlausible(string name) => Assert.IsFalse(FileEndpoints.IsPlausibleName(name));

    [TestMethod]
    public void AttachmentUrl_PointsToThisSite() =>
        Assert.AreEqual("/files/3f2504e0-4f89-11d3-9a0c-0305e82c3301.pdf",
            FileApiRouting.AttachmentUrl("3f2504e0-4f89-11d3-9a0c-0305e82c3301.pdf"));
}
