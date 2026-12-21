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
using System.Security.Claims;
using Webbist.AideEnLigne.UI.Blazor.Authentication;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;

namespace Webbist.AideEnLigne.Tests.Authentication;

[TestClass]
public class RoleRefresherTests
{
    private static readonly Guid UserId = Guid.Parse("0b5d6f0e-2c1c-4a56-9b0a-4f8d3a1f7e21");

    private sealed class FakeClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private static ClaimsPrincipal CookiePrincipal(params string[] roles)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, UserId.ToString("D")), new(ClaimTypes.GivenName, "Ada") };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies"));
    }

    private static UserHttpClient Users(StubHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("https://api.example/") });

    private static StubHandler ApiReturning(string role) =>
        StubHandler.Json(HttpStatusCode.OK, new { id = UserId, firstname = "Ada", lastname = "Lovelace", club = "Club", microsite = "https://club.example/", role });

    [TestMethod]
    public async Task RoleChangedToAdminInDatabase_IsAppliedToTheCookiePrincipal()
    {
        var refresher = new RoleRefresher(new FakeClock());

        var refreshed = await refresher.RefreshAsync(CookiePrincipal("User"), Users(ApiReturning("admin")));

        Assert.IsNotNull(refreshed);
        Assert.IsTrue(refreshed.IsInRole("Admin"));
        Assert.IsTrue(refreshed.IsInRole("User"));
        Assert.AreEqual("Ada", refreshed.FindFirst(ClaimTypes.GivenName)?.Value);
    }

    [TestMethod]
    public async Task AdminRevokedInDatabase_IsRemovedFromTheCookiePrincipal()
    {
        var refresher = new RoleRefresher(new FakeClock());

        var refreshed = await refresher.RefreshAsync(CookiePrincipal("Admin", "User"), Users(ApiReturning("user")));

        Assert.IsNotNull(refreshed);
        Assert.IsFalse(refreshed.IsInRole("Admin"));
        Assert.IsTrue(refreshed.IsInRole("User"));
    }

    [TestMethod]
    public async Task SameRole_ChangesNothing()
    {
        var refresher = new RoleRefresher(new FakeClock());

        Assert.IsNull(await refresher.RefreshAsync(CookiePrincipal("Admin", "User"), Users(ApiReturning("admin"))));
    }

    [TestMethod]
    public async Task UnreachableApi_KeepsTheCookieRole()
    {
        var refresher = new RoleRefresher(new FakeClock());

        var refreshed = await refresher.RefreshAsync(CookiePrincipal("Admin", "User"), Users(StubHandler.Throw(new HttpRequestException("down"))));

        Assert.IsNull(refreshed);
    }

    [TestMethod]
    public async Task RoleIsCachedBetweenRequests_ThenReadAgainWhenStale()
    {
        var clock = new FakeClock();
        var refresher = new RoleRefresher(clock);
        var handler = ApiReturning("user");
        var users = Users(handler);

        await refresher.RefreshAsync(CookiePrincipal("User"), users);
        await refresher.RefreshAsync(CookiePrincipal("User"), users);
        Assert.HasCount(1, handler.Requests);

        clock.Now = clock.Now.AddMinutes(3);
        await refresher.RefreshAsync(CookiePrincipal("User"), users);
        Assert.HasCount(2, handler.Requests);
    }

    [TestMethod]
    public async Task PrincipalWithoutUserId_IsLeftUntouched()
    {
        var refresher = new RoleRefresher(new FakeClock());
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, "User")], "Cookies"));

        Assert.IsNull(await refresher.RefreshAsync(anonymous, Users(ApiReturning("admin"))));
    }
}
