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

using Webbist.AideEnLigne.UI.Blazor.Models;
using Webbist.AideEnLigne.UI.Blazor.Routing;

namespace Webbist.AideEnLigne.UI.Blazor.HttpClients;

/// <summary>
/// Represents the client responsible for interacting with the Answer Vote API.
/// </summary>
/// <param name="http"><c>HttpClient</c> instance used for sending requests.</param>
public class AnswerVoteHttpClient(HttpClient http)
{
    /// <summary>
    /// Sends a request to toggle the vote for a specific answer by a user.
    /// </summary>
    /// <param name="answerVoteRequest">The <see cref="AnswerVoteRequest"/> containing the user ID and answer ID.</param>
    /// <returns>
    /// A <c>bool</c> indicating whether the vote was successfully toggled.
    /// </returns>
    public async Task<bool> ToggleVoteAsync(AnswerVoteRequest answerVoteRequest)
    {
        try
        {
            var response = await http.PostAsJsonAsync(AnswerVoteApiRouting.ToggleVoteRoute, answerVoteRequest);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error toggling vote: {e.Message}");
            return false;
        }
    }
}