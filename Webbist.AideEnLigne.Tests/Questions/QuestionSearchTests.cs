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

using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Services.Questions;

namespace Webbist.AideEnLigne.Tests.Questions;

[TestClass]
public class QuestionSearchTests
{
    private static Question Q(string title, string content = "texte", string visibility = "Public", string status = "Open",
                              string created = "2026-03-10", params string[] categories) => new()
    {
        Id = Guid.NewGuid(),
        Title = title,
        Content = content,
        Visibility = visibility,
        Status = status,
        CreatedAt = DateTime.Parse(created, System.Globalization.CultureInfo.InvariantCulture),
        Categories = categories.Select(c => new Category { Name = c }).ToList()
    };

    private static List<string> Titles(IEnumerable<Question> questions, QuestionSearchRequest request) =>
        QuestionSearch.Apply(questions.AsQueryable(), request).Select(q => q.Title).ToList();

    [TestMethod]
    public void TextWithApostropheAndQuotes_IsTreatedAsPlainText()
    {
        var questions = new[] { Q("Qu'est-ce que l'assurance ?"), Q("Autre") };

        CollectionAssert.AreEqual(new[] { "Qu'est-ce que l'assurance ?" }, Titles(questions, new() { Query = "l'assurance" }));
        Assert.IsEmpty(Titles(questions, new() { Query = "') or 1 eq 1 or ('" }));
    }

    [TestMethod]
    public void Text_MatchesTitleOrContent()
    {
        var questions = new[] { Q("Inscription", "rien"), Q("Autre", "tournoi d'automne"), Q("Divers") };

        CollectionAssert.AreEquivalent(new[] { "Autre" }, Titles(questions, new() { Query = "tournoi" }));
        CollectionAssert.AreEquivalent(new[] { "Inscription" }, Titles(questions, new() { Query = "Inscription" }));
    }

    [TestMethod]
    public void Visibility_OnlyMatchingQuestionsAreKept()
    {
        var questions = new[] { Q("Publique"), Q("Privée", visibility: "Private") };

        CollectionAssert.AreEqual(new[] { "Publique" }, Titles(questions, new() { Visibility = "Public" }));
    }

    [TestMethod]
    public void ToDate_IncludesTheWholeLastDay()
    {
        var questions = new[]
        {
            Q("Veille", created: "2026-03-09 23:59"),
            Q("Jour même", created: "2026-03-10 15:30"),
            Q("Lendemain", created: "2026-03-11 00:00")
        };

        CollectionAssert.AreEquivalent(new[] { "Veille", "Jour même" }, Titles(questions, new() { To = new DateTime(2026, 3, 10) }));
        CollectionAssert.AreEquivalent(new[] { "Jour même", "Lendemain" }, Titles(questions, new() { From = new DateTime(2026, 3, 10) }));
    }

    [TestMethod]
    public void StatusesAndCategories_MatchAnyOfTheValues()
    {
        var questions = new[]
        {
            Q("A", status: "Open", categories: "Règlements"),
            Q("B", status: "Resolved", categories: "Finances"),
            Q("C", status: "Pending", categories: ["Règlements", "Finances"])
        };

        CollectionAssert.AreEquivalent(new[] { "A", "B" }, Titles(questions, new() { Statuses = ["Open", "Resolved"] }));
        CollectionAssert.AreEquivalent(new[] { "B", "C" }, Titles(questions, new() { Categories = ["Finances"] }));
        CollectionAssert.AreEquivalent(new[] { "C" }, Titles(questions, new() { Statuses = ["Pending"], Categories = ["Finances"] }));
    }

    [TestMethod]
    public void Results_AreOrderedFromNewestToOldest()
    {
        var questions = new[] { Q("Ancienne", created: "2026-01-01"), Q("Récente", created: "2026-03-01"), Q("Milieu", created: "2026-02-01") };

        CollectionAssert.AreEqual(new[] { "Récente", "Milieu", "Ancienne" }, Titles(questions, new()));
    }
}
