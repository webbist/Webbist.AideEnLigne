using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Webbist.AideEnLigne.UI.Blazor.Configuration;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;

namespace Webbist.AideEnLigne.Tests.HttpClients;

[TestClass]
public class ApiAuthHandlerTests
{
    private const string Key = "0123456789abcdef0123456789abcdef-secret";

    private sealed class FakeAuthentication(ClaimsPrincipal user, bool outsideCircuit = false) : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
            outsideCircuit
                ? throw new InvalidOperationException("Outside of a circuit.")
                : Task.FromResult(new AuthenticationState(user));
    }

    private static ClaimsPrincipal Principal(string id) =>
        new(new ClaimsIdentity(id == null ? [] : [new Claim(ClaimTypes.NameIdentifier, id)], "test"));

    private static async Task<HttpRequestMessage> SendAsync(AuthenticationStateProvider authentication, HttpContext context = null)
    {
        var stub = StubHandler.Status(HttpStatusCode.OK);
        var handler = new ApiAuthHandler(
            Options.Create(new ApiOptions { BaseUrl = "http://api", Key = Key }),
            authentication,
            new HttpContextAccessor { HttpContext = context })
        {
            InnerHandler = stub
        };

        using var client = new HttpClient(handler);
        var request = new HttpRequestMessage(HttpMethod.Get, "http://api/v1/question/1");
        request.Headers.Add(ApiAuthHandler.UserIdHeader, Guid.NewGuid().ToString());
        using var _ = await client.SendAsync(request);
        return stub.Requests.Single();
    }

    [TestMethod]
    public async Task SignedInUser_SendsKeyAndUserId()
    {
        var id = Guid.NewGuid();

        var request = await SendAsync(new FakeAuthentication(Principal(id.ToString())));

        Assert.AreEqual(Key, request.Headers.GetValues(ApiAuthHandler.ApiKeyHeader).Single());
        Assert.AreEqual(id.ToString(), request.Headers.GetValues(ApiAuthHandler.UserIdHeader).Single());
    }

    [TestMethod]
    public async Task Anonymous_SendsTheKeyOnly_AndDropsAnyForgedUserId()
    {
        var request = await SendAsync(new FakeAuthentication(Principal(null)));

        Assert.IsTrue(request.Headers.Contains(ApiAuthHandler.ApiKeyHeader));
        Assert.IsFalse(request.Headers.Contains(ApiAuthHandler.UserIdHeader));
    }

    [TestMethod]
    public async Task MalformedUserIdClaim_IsNotSent()
    {
        var request = await SendAsync(new FakeAuthentication(Principal("not-a-guid")));

        Assert.IsFalse(request.Headers.Contains(ApiAuthHandler.UserIdHeader));
    }

    [TestMethod]
    public async Task OutsideCircuit_FallsBackOnTheHttpContextUser()
    {
        var id = Guid.NewGuid();
        var context = new DefaultHttpContext { User = Principal(id.ToString()) };

        var request = await SendAsync(new FakeAuthentication(null, outsideCircuit: true), context);

        Assert.AreEqual(id.ToString(), request.Headers.GetValues(ApiAuthHandler.UserIdHeader).Single());
    }

    [TestMethod]
    public async Task OutsideCircuitAndHttpContext_SendsTheKeyOnly()
    {
        var request = await SendAsync(new FakeAuthentication(null, outsideCircuit: true));

        Assert.IsTrue(request.Headers.Contains(ApiAuthHandler.ApiKeyHeader));
        Assert.IsFalse(request.Headers.Contains(ApiAuthHandler.UserIdHeader));
    }
}
