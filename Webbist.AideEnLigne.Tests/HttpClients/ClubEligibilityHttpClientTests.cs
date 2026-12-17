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
using Webbist.AideEnLigne.UI.Blazor.Configuration;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Webbist.AideEnLigne.Tests.HttpClients;

[TestClass]
public class ClubEligibilityHttpClientTests
{
    private const string ApiKey = "secret-key-for-tests";
    private static readonly Guid UserId = Guid.Parse("0b5d6f0e-2c1c-4a56-9b0a-4f8d3a1f7e21");

    private static ClubEligibilityHttpClient Create(StubHandler handler) =>
        new(new HttpClient(handler),
            Options.Create(new ProductApiOptions
            {
                EligibilityApiUrl = "https://tel.example/api/eligibility/",
                EligibilityApiKey = ApiKey
            }),
            NullLogger<ClubEligibilityHttpClient>.Instance);

    private static object Payload(string clubName = "Club Test", string micrositeUrl = "https://club.example/", string photoUrl = "https://club.example/p.jpg")
        => new { firstName = "Ada", lastName = "Lovelace", clubName, micrositeUrl, photoUrl };

    [TestMethod]
    public async Task Check_200_ReturnsEligibleWithProfile()
    {
        var handler = StubHandler.Json(HttpStatusCode.OK, Payload());

        var result = await Create(handler).CheckAsync(UserId);

        Assert.IsTrue(result.IsEligible);
        Assert.AreEqual("Ada", result.FirstName);
        Assert.AreEqual("Lovelace", result.LastName);
        Assert.AreEqual("Club Test", result.ClubName);
        Assert.AreEqual("https://club.example/", result.MicrositeUrl);
        Assert.AreEqual("https://club.example/p.jpg", result.PhotoUrl);
    }

    [TestMethod]
    public async Task Check_SendsKeyHeaderAndUserIdInUrl()
    {
        var handler = StubHandler.Json(HttpStatusCode.OK, Payload());

        await Create(handler).CheckAsync(UserId);

        var request = handler.Requests.Single();
        Assert.AreEqual($"https://tel.example/api/eligibility/{UserId:D}", request.RequestUri!.ToString());
        Assert.AreEqual(ApiKey, request.Headers.GetValues("X-Api-Key").Single());
    }

    [TestMethod]
    [DataRow(HttpStatusCode.NotFound)]
    [DataRow(HttpStatusCode.Unauthorized)]
    [DataRow(HttpStatusCode.InternalServerError)]
    [DataRow(HttpStatusCode.Redirect)]
    public async Task Check_NonOkStatus_IsNotEligible(HttpStatusCode status)
    {
        var result = await Create(StubHandler.Status(status)).CheckAsync(UserId);

        Assert.IsFalse(result.IsEligible);
    }

    [TestMethod]
    public async Task Check_NetworkError_IsNotEligible()
    {
        var result = await Create(StubHandler.Throw(new HttpRequestException("boom"))).CheckAsync(UserId);

        Assert.IsFalse(result.IsEligible);
    }

    [TestMethod]
    public async Task Check_Timeout_IsNotEligible()
    {
        var result = await Create(StubHandler.Throw(new TaskCanceledException())).CheckAsync(UserId);

        Assert.IsFalse(result.IsEligible);
    }

    [TestMethod]
    public async Task Check_InvalidJson_IsNotEligible()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("not json") });

        var result = await Create(handler).CheckAsync(UserId);

        Assert.IsFalse(result.IsEligible);
    }

    [TestMethod]
    public async Task Check_MissingClub_IsNotEligible()
    {
        var result = await Create(StubHandler.Json(HttpStatusCode.OK, Payload(clubName: ""))).CheckAsync(UserId);

        Assert.IsFalse(result.IsEligible);
    }

    [TestMethod]
    public async Task Check_ClubTooLong_IsNotEligible()
    {
        var result = await Create(StubHandler.Json(HttpStatusCode.OK, Payload(clubName: new string('x', 101)))).CheckAsync(UserId);

        Assert.IsFalse(result.IsEligible);
    }

    [TestMethod]
    [DataRow("http://club.example/")]
    [DataRow("javascript:alert(1)")]
    [DataRow("not a url")]
    [DataRow("")]
    public async Task Check_InvalidMicrosite_IsNotEligible(string microsite)
    {
        var result = await Create(StubHandler.Json(HttpStatusCode.OK, Payload(micrositeUrl: microsite))).CheckAsync(UserId);

        Assert.IsFalse(result.IsEligible);
    }

    [TestMethod]
    public async Task Check_InvalidPhoto_IsIgnoredButStillEligible()
    {
        var result = await Create(StubHandler.Json(HttpStatusCode.OK, Payload(photoUrl: "http://club.example/p.jpg"))).CheckAsync(UserId);

        Assert.IsTrue(result.IsEligible);
        Assert.IsNull(result.PhotoUrl);
    }
}
