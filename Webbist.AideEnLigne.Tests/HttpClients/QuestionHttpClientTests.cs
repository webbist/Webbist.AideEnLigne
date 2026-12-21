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
using Microsoft.AspNetCore.WebUtilities;
using Webbist.AideEnLigne.UI.Blazor.Components.Enums;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;

namespace Webbist.AideEnLigne.Tests.HttpClients;

[TestClass]
public class QuestionHttpClientTests
{
    private static readonly object EmptyPage = new { items = Array.Empty<object>(), totalCount = 0 };

    private static (QuestionHttpClient Client, StubHandler Handler) Create(StubHandler handler = null)
    {
        handler ??= StubHandler.Json(HttpStatusCode.OK, EmptyPage);
        return (new QuestionHttpClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.example/") }), handler);
    }

    [TestMethod]
    public async Task Search_SendsEveryValueEncodedAsAQueryParameter()
    {
        var (client, handler) = Create();

        await client.SearchQuestionsAsync(QuestionVisibility.Public, "l'assurance & co", new DateTime(2026, 3, 1), new DateTime(2026, 3, 31),
                                          ["Open", "Pending"], ["Règlements"], 2, 20);

        var uri = handler.Requests.Single().RequestUri;
        Assert.AreEqual("/v1/question/search", uri.AbsolutePath);
        Assert.DoesNotContain("$filter", uri.Query);

        var query = QueryHelpers.ParseQuery(uri.Query);
        Assert.AreEqual("Public", query["visibility"].ToString());
        Assert.AreEqual("l'assurance & co", query["query"].ToString());
        Assert.AreEqual("2026-03-01", query["from"].ToString());
        Assert.AreEqual("2026-03-31", query["to"].ToString());
        CollectionAssert.AreEqual(new[] { "Open", "Pending" }, query["statuses"].ToArray());
        CollectionAssert.AreEqual(new[] { "Règlements" }, query["categories"].ToArray());
        Assert.AreEqual("2", query["page"].ToString());
        Assert.AreEqual("20", query["pageSize"].ToString());
    }

    [TestMethod]
    public async Task Search_ReturnsTheItemsAndTheTotalCount()
    {
        var body = new { items = new[] { new { id = Guid.NewGuid(), title = "Une question", categories = Array.Empty<string>() } }, totalCount = 41 };
        var (client, _) = Create(StubHandler.Json(HttpStatusCode.OK, body));

        var page = await client.SearchQuestionsAsync(QuestionVisibility.Public, null, null, null, null, null, 1, 20);

        Assert.AreEqual(41, page.TotalCount);
        Assert.AreEqual("Une question", page.Items.Single().Title);
    }

    [TestMethod]
    public async Task Search_ReturnsNullWhenTheApiFails()
    {
        var (client, _) = Create(StubHandler.Status(HttpStatusCode.InternalServerError));

        Assert.IsNull(await client.SearchQuestionsAsync(QuestionVisibility.Public, null, null, null, null, null, 1, 20));
    }

    [TestMethod]
    public async Task Suggestions_AreTheFirstTenPublicMatches()
    {
        var (client, handler) = Create();

        await client.GetSuggestedQuestionsAsync("tournoi");

        var query = QueryHelpers.ParseQuery(handler.Requests.Single().RequestUri.Query);
        Assert.AreEqual("tournoi", query["query"].ToString());
        Assert.AreEqual("Public", query["visibility"].ToString());
        Assert.AreEqual("10", query["pageSize"].ToString());
    }
}
