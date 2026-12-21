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

using Webbist.AideEnLigne.Services.AnswerVotes;
using Webbist.AideEnLigne.API.Security;
using Microsoft.AspNetCore.Mvc;

namespace Webbist.AideEnLigne.API.Controllers;

/// <summary>
/// Represents the controller responsible for managing answer vote-related API endpoints.
/// </summary>
/// <param name="voteService">The service responsible for answer vote management.</param>
/// <param name="logger">The logging service.</param>
[ApiController]
[Route("v1/[controller]")]
public class AnswerVoteController(IAnswerVoteService voteService, ILogger<AnswerVoteController> logger) : ControllerBase
{
    /// <summary>
    /// Toggles the vote for a specific answer by a user.
    /// </summary>
    /// <param name="request">The request containing the user ID and answer ID.</param>
    /// <returns>
    /// - <c>200 OK</c>: If the vote was successfully toggled. <br/>
    /// - <c>404 Not Found</c>: If the answer or user does not exist. <br/>
    /// - <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpPost("toggle")]
    public async Task<IActionResult> ToggleVote([FromBody] AnswerVoteRequest request)
    {
        try
        {
            if (Request.GetCallerId() is not { } caller) return Unauthorized();

            request.UserId = caller;
            var result = await voteService.ToggleVoteAsync(request);
            return result ? Ok() : NotFound();
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while toggling the vote.");
            return StatusCode(500, e.Message);
        }
    }
}