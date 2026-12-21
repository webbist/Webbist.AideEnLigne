using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Webbist.AideEnLigne.API.Security;

namespace Webbist.AideEnLigne.Tests.Security;

[TestClass]
public class ApiKeyMiddlewareTests
{
    private const string Key = "0123456789abcdef0123456789abcdef-secret";

    private static async Task<(int Status, bool Reached)> SendAsync(string header)
    {
        var reached = false;
        var middleware = new ApiKeyMiddleware(_ => { reached = true; return Task.CompletedTask; },
            Options.Create(new ApiKeyOptions { Key = Key }));

        var context = new DefaultHttpContext();
        if (header != null) context.Request.Headers[ApiKeyMiddleware.HeaderName] = header;

        await middleware.InvokeAsync(context);
        return (context.Response.StatusCode, reached);
    }

    [TestMethod]
    public async Task ValidKey_LetsTheRequestThrough()
    {
        var (status, reached) = await SendAsync(Key);

        Assert.IsTrue(reached);
        Assert.AreEqual(StatusCodes.Status200OK, status);
    }

    [TestMethod]
    public async Task MissingKey_IsRefused()
    {
        var (status, reached) = await SendAsync(null);

        Assert.IsFalse(reached);
        Assert.AreEqual(StatusCodes.Status401Unauthorized, status);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("wrong")]
    [DataRow("0123456789abcdef0123456789abcdef-secre")]
    [DataRow("0123456789abcdef0123456789abcdef-secret ")]
    [DataRow("0123456789ABCDEF0123456789ABCDEF-SECRET")]
    public async Task WrongKey_IsRefused(string header)
    {
        var (status, reached) = await SendAsync(header);

        Assert.IsFalse(reached);
        Assert.AreEqual(StatusCodes.Status401Unauthorized, status);
    }

    [TestMethod]
    public void ShortKey_FailsConfigurationValidation()
    {
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        var options = new ApiKeyOptions { Key = "short" };

        var valid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
            options, new System.ComponentModel.DataAnnotations.ValidationContext(options), results, true);

        Assert.IsFalse(valid);
    }

    [TestMethod]
    public void MissingKey_FailsConfigurationValidation()
    {
        var options = new ApiKeyOptions();

        var valid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
            options, new System.ComponentModel.DataAnnotations.ValidationContext(options), [], true);

        Assert.IsFalse(valid);
    }
}
