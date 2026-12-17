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

using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Webbist.AideEnLigne.UI.Blazor.Authentication;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;
using Webbist.AideEnLigne.UI.Blazor.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Webbist.AideEnLigne.Tests.Authentication;

[TestClass]
public class AfterLoginProcessorTests
{
    private static readonly Guid Sub = Guid.Parse("0b5d6f0e-2c1c-4a56-9b0a-4f8d3a1f7e21");

    private sealed class FakeEligibility(ClubEligibilityResult result) : IClubEligibilityClient
    {
        public List<Guid> Calls { get; } = [];

        public Task<ClubEligibilityResult> CheckAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            Calls.Add(userId);
            return Task.FromResult(result);
        }
    }

    private static readonly ClubEligibilityResult Eligible =
        new(true, "Ada", "Lovelace", "Club Test", "https://club.example/", "https://club.example/p.jpg");

    private static ClaimsPrincipal External(string sub, string email = "ada@example.com")
    {
        var claims = new List<Claim>();
        if (sub != null) claims.Add(new Claim("sub", sub));
        if (email != null) claims.Add(new Claim("email", email));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private static object ExistingUser(string role, string email = "old@example.com") =>
        new { id = Sub, firstname = "Old", lastname = "Name", email, photo = (string)null, club = "Old Club", microsite = "https://old.example/", role };

    private static AfterLoginProcessor Create(ClubEligibilityResult eligibility, StubHandler users, out FakeEligibility fake)
    {
        fake = new FakeEligibility(eligibility);
        var http = new HttpClient(users) { BaseAddress = new Uri("https://api.example/") };
        return new AfterLoginProcessor(fake, new UserHttpClient(http), NullLogger<AfterLoginProcessor>.Instance);
    }

    private static HttpResponseMessage Route(HttpRequestMessage request, object existing)
    {
        if (request.Method == HttpMethod.Get)
            return existing == null
                ? new HttpResponseMessage(HttpStatusCode.NotFound)
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(existing) };
        return new HttpResponseMessage(HttpStatusCode.OK);
    }

    [TestMethod]
    public async Task NewUser_IsCreatedWithSubAsIdAndUserRole()
    {
        var handler = new StubHandler(r => Route(r, null));
        var processor = Create(Eligible, handler, out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.IsTrue(result.Succeeded);
        var post = handler.Requests.Single(r => r.Method == HttpMethod.Post);
        var body = await post.Content!.ReadFromJsonAsync<UserApiRequest>();
        Assert.AreEqual(Sub, body!.Id);
        var raw = await post.Content!.ReadAsStringAsync();
        Assert.IsFalse(raw.Contains("role", StringComparison.OrdinalIgnoreCase), "le rôle n'est jamais envoyé à la création");
        Assert.AreEqual("ada@example.com", body.Email);
        Assert.AreEqual("Club Test", body.Club);
        Assert.AreEqual("https://club.example/", body.Microsite);
        Assert.IsTrue(result.Principal.IsInRole("User"));
        Assert.IsFalse(result.Principal.IsInRole("Admin"));
    }

    [TestMethod]
    public async Task ExistingUser_IsFoundByIdAndProfileUpdated_EvenWhenEmailChanged()
    {
        var handler = new StubHandler(r => Route(r, ExistingUser("user", email: "previous@example.com")));
        var processor = Create(Eligible, handler, out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D"), "new@example.com"));

        Assert.IsTrue(result.Succeeded);
        Assert.IsFalse(handler.Requests.Any(r => r.Method == HttpMethod.Post), "aucune création");
        var put = handler.Requests.Single(r => r.Method == HttpMethod.Put);
        var body = await put.Content!.ReadFromJsonAsync<UserProfileApiRequest>();
        Assert.AreEqual(Sub, body!.Id);
        Assert.AreEqual("new@example.com", body.Email);
        Assert.AreEqual("Club Test", body.Club);
        Assert.AreEqual("new@example.com", result.Principal.FindFirst(ClaimTypes.Email)!.Value);
        Assert.AreEqual(Sub.ToString("D"), result.Principal.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    [TestMethod]
    public async Task NoLookupByEmail_OnlyById()
    {
        var handler = new StubHandler(r => Route(r, null));
        var processor = Create(Eligible, handler, out _);

        await processor.ProcessAsync(External(Sub.ToString("D")));

        var get = handler.Requests.Single(r => r.Method == HttpMethod.Get);
        Assert.IsTrue(get.RequestUri!.AbsolutePath.EndsWith(Sub.ToString("D")));
        Assert.IsFalse(get.RequestUri.ToString().Contains("example.com"));
    }

    [TestMethod]
    public async Task ExistingAdmin_KeepsRoleAndGetsBothRoles()
    {
        var handler = new StubHandler(r => Route(r, ExistingUser("admin")));
        var processor = Create(Eligible, handler, out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.IsTrue(result.Principal.IsInRole("Admin"));
        Assert.IsTrue(result.Principal.IsInRole("User"));
        var put = handler.Requests.Single(r => r.Method == HttpMethod.Put);
        var raw = await put.Content!.ReadAsStringAsync();
        Assert.IsFalse(raw.Contains("role", StringComparison.OrdinalIgnoreCase), "le rôle n'est jamais envoyé en mise à jour");
    }

    [TestMethod]
    public async Task NotEligible_IsDeniedWithoutCallingUserApi()
    {
        var handler = new StubHandler(r => Route(r, null));
        var processor = Create(ClubEligibilityResult.NotEligible, handler, out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(0, handler.Requests.Count);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("not-a-guid")]
    [DataRow("00000000-0000-0000-0000-000000000000")]
    [DataRow("0b5d6f0e2c1c4a569b0a4f8d3a1f7e21")]
    public async Task InvalidSub_IsDeniedWithoutCallingAnything(string sub)
    {
        var handler = new StubHandler(r => Route(r, null));
        var processor = Create(Eligible, handler, out var eligibility);

        var result = await processor.ProcessAsync(External(sub));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(0, eligibility.Calls.Count);
        Assert.AreEqual(0, handler.Requests.Count);
    }

    [TestMethod]
    public async Task MissingEmail_IsDenied()
    {
        var processor = Create(Eligible, new StubHandler(r => Route(r, null)), out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D"), email: null));

        Assert.IsFalse(result.Succeeded);
    }

    [TestMethod]
    public async Task UserApiLookupFailure_IsDenied_AndNeverCreates()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var processor = Create(Eligible, handler, out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.IsFalse(result.Succeeded);
        Assert.IsFalse(handler.Requests.Any(r => r.Method == HttpMethod.Post));
    }

    [TestMethod]
    public async Task UserApiUnreachable_IsDenied()
    {
        var processor = Create(Eligible, StubHandler.Throw(new HttpRequestException("down")), out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.IsFalse(result.Succeeded);
    }

    [TestMethod]
    public async Task ProfileUpdateFailure_IsDenied()
    {
        var handler = new StubHandler(r => r.Method == HttpMethod.Get
            ? Route(r, ExistingUser("user"))
            : new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var processor = Create(Eligible, handler, out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.IsFalse(result.Succeeded);
    }

    [TestMethod]
    public async Task CreateFailure_IsDenied()
    {
        var handler = new StubHandler(r => r.Method == HttpMethod.Get
            ? Route(r, null)
            : new HttpResponseMessage(HttpStatusCode.BadRequest));
        var processor = Create(Eligible, handler, out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.IsFalse(result.Succeeded);
    }

    [TestMethod]
    public async Task Claims_UseDefaultPhotoWhenNoneProvided()
    {
        var noPhoto = Eligible with { PhotoUrl = null };
        var processor = Create(noPhoto, new StubHandler(r => Route(r, null)), out _);

        var result = await processor.ProcessAsync(External(Sub.ToString("D")));

        Assert.AreEqual(AfterLoginProcessor.DefaultPhoto, result.Principal.FindFirst("photo")!.Value);
        Assert.AreEqual("Club Test", result.Principal.FindFirst("club")!.Value);
    }
}
