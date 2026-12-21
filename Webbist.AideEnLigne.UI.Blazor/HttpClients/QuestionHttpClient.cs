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

using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;
using Webbist.AideEnLigne.UI.Blazor.Components.Enums;
using Webbist.AideEnLigne.UI.Blazor.Routing;
using Webbist.AideEnLigne.UI.Blazor.Models;

namespace Webbist.AideEnLigne.UI.Blazor.HttpClients;

/// <summary>
/// Represents the client responsible for interacting with the Question API.
/// </summary>
/// <param name="http"><c>HttpClient</c> instance used for sending requests.</param>
public class QuestionHttpClient(HttpClient http)
{
    /// <summary>
    /// Sends a request to create a new question in the system.
    /// </summary>
    /// <remarks>
    /// Allows users to submit questions through the UI, which are then stored in the backend for other users to view and respond to.
    /// </remarks>
    /// <param name="question">The <see cref="QuestionRequest"/> entity containing user input.</param>
    /// <returns>
    /// The created <see cref="QuestionApiResponse"/> entity if successful; otherwise, <c>null</c> in case of an error.
    /// </returns>
    public async Task<QuestionApiResponse> CreateQuestionAsync(QuestionRequest question)
    {
        try
        {
            var result = await http.PostAsJsonAsync(QuestionApiRouting.CreateRoute, question);
            return await result.Content.ReadFromJsonAsync<QuestionApiResponse>();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error creating question: {e.Message}");
            return null;
        }
    }

    /// <summary>
    /// Sends a request to retrieve a specific question by its ID.
    /// </summary>
    /// <param name="id">The ID of the question to retrieve.</param>
    /// <returns>
    /// The <see cref="QuestionApiResponse"/> entity if successful; otherwise, <c>null</c> in case of an error.
    /// </returns>
    public async Task<QuestionApiResponse> GetQuestionAsync(Guid id)
    {
        try
        {
            var result = await http.GetFromJsonAsync<QuestionApiResponse>($"{QuestionApiRouting.GetByIdRoute(id)}");
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error getting question: {e.Message}");
            return null;
        }
    }
    
    /// <summary>
    /// Sends a request to update an existing question in the system.
    /// </summary>
    /// <param name="id">The ID of the question to update.</param>
    /// <param name="updatedQuestion">The <see cref="QuestionRequest"/> entity containing updated question details.</param>
    /// <returns>
    /// A <c>bool</c> indicating whether the update was successful or not.
    /// </returns>
    public async Task<bool> UpdateQuestionAsync(Guid id, QuestionRequest updatedQuestion)
    {
        try
        {
            var result = await http.PutAsJsonAsync(QuestionApiRouting.UpdateRoute(id), updatedQuestion);
            return result.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error updating question: {e.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// Sends a request to retrieve all questions created by a specific user.
    /// </summary>
    /// <param name="userId">The ID of the user whose questions to retrieve.</param>
    /// <returns>
    /// A collection of <see cref="QuestionApiResponse"/> entities if successful; otherwise, <c>null</c> in case of an error.
    /// </returns>
    public async Task<IEnumerable<QuestionApiResponse>> GetQuestionsByUserIdAsync(Guid userId)
    {
        try
        {
            var query = $"$orderby=CreatedAt desc&$filter=User/Id eq {userId}";
            var url = $"{QuestionApiRouting.GetAllRoute}?{query}";
            var result = await http.GetFromJsonAsync<IEnumerable<QuestionApiResponse>>(url);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error getting questions by user ID: {e.Message}");
            return null;
        }
    }

    /// <summary>
    /// Sends a request to delete an existing question from the system.
    /// </summary>
    /// <param name="id">The ID of the question to delete.</param>
    /// <returns>
    /// A <c>bool</c> indicating whether the deletion was successful or not.
    /// </returns>
    public async Task<bool> DeleteQuestionAsync(Guid id)
    {
        try
        {
            var result = await http.DeleteAsync(QuestionApiRouting.DeleteRoute(id));
            return result.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error deleting question: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Retrieves the few questions that best match a text, to suggest them while the user types.
    /// </summary>
    /// <param name="search">The text to look for in titles and contents.</param>
    /// <returns>The matching public questions; otherwise, <c>null</c> in case of an error.</returns>
    public async Task<IEnumerable<QuestionApiResponse>> GetSuggestedQuestionsAsync(string search)
    {
        var page = await SearchQuestionsAsync(QuestionVisibility.Public, search, null, null, null, null, 1, 10);
        return page?.Items;
    }

    /// <summary>
    /// Retrieves one page of questions filtered by visibility, search term, date range, statuses and categories.
    /// </summary>
    /// <remarks>
    /// Every value is sent as an encoded query-string parameter and bound by the API: nothing is interpreted as a query expression.
    /// </remarks>
    /// <param name="visibility">The visibility filter for questions (<c>public</c> or <c>private</c>).</param>
    /// <param name="search">The search term to filter questions by title or content.</param>
    /// <param name="from">The first day (inclusive) of the creation date range.</param>
    /// <param name="to">The last day (inclusive) of the creation date range.</param>
    /// <param name="statuses">A list of statuses to filter questions by.</param>
    /// <param name="categories">A list of categories to filter questions by.</param>
    /// <param name="page">The 1-based page number.</param>
    /// <param name="pageSize">The number of questions per page.</param>
    /// <returns>
    /// A <see cref="PagedApiResponse{T}"/> of <see cref="QuestionApiResponse"/> if successful; otherwise, <c>null</c> in case of an error.
    /// </returns>
    public async Task<PagedApiResponse<QuestionApiResponse>> SearchQuestionsAsync(QuestionVisibility visibility,
                                                                                 string search,
                                                                                 DateTime? from,
                                                                                 DateTime? to,
                                                                                 IEnumerable<string> statuses,
                                                                                 IEnumerable<string> categories,
                                                                                 int page,
                                                                                 int pageSize)
    {
        try
        {
            var url = BuildSearchUrl(visibility, search, from, to, statuses, categories, page, pageSize);
            return await http.GetFromJsonAsync<PagedApiResponse<QuestionApiResponse>>(url);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error searching questions: {e.Message}");
            return null;
        }
    }

    private static string BuildSearchUrl(QuestionVisibility visibility,
                                          string search,
                                          DateTime? from,
                                          DateTime? to,
                                          IEnumerable<string> statuses,
                                          IEnumerable<string> categories,
                                          int page,
                                          int pageSize)
    {
        var query = new List<KeyValuePair<string, string>>
        {
            new("visibility", visibility.ToString()),
            new("page", page.ToString(CultureInfo.InvariantCulture)),
            new("pageSize", pageSize.ToString(CultureInfo.InvariantCulture))
        };

        if (!string.IsNullOrWhiteSpace(search))
            query.Add(new("query", search));
        if (from.HasValue)
            query.Add(new("from", from.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        if (to.HasValue)
            query.Add(new("to", to.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));

        query.AddRange((statuses ?? []).Select(s => new KeyValuePair<string, string>("statuses", s)));
        query.AddRange((categories ?? []).Select(c => new KeyValuePair<string, string>("categories", c)));

        return QueryHelpers.AddQueryString(QuestionApiRouting.SearchRoute, query);
    }
}