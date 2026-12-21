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

using Webbist.AideEnLigne.Services.Questions;
using Webbist.AideEnLigne.API.Security;
using Webbist.AideEnLigne.Services.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace Webbist.AideEnLigne.API.Controllers;

/// <summary>
/// Represents the API Controller for managing user-submitted questions.
/// </summary>
/// <param name="questionService">The service responsible for question management.</param>
/// <param name="logger">The logging service.</param>
[ApiController]
[Route("v1/[controller]")]
public class QuestionController(IQuestionService questionService, AccessPolicy access, ILogger<QuestionController> logger) : ControllerBase
{
    /// <summary>
    /// Creates a new question in the system.
    /// </summary>
    /// <remarks>
    /// This endpoint is used by the frontend application to submit user-generated questions 
    /// to the system, ensuring the data is validated and stored appropriately.
    /// </remarks>
    /// <param name="questionDto">The question data submitted by the user.</param>
    /// <returns>
    /// - <c>200 OK</c>: Returns the created question details. <br/>
    /// - <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [Route("Create")]
    [HttpPost]
    public async Task<IActionResult> CreateQuestion(QuestionRequest questionDto)
    {
        try
        {
            if (Request.GetCallerId() is not { } caller) return Unauthorized();

            // The author is the caller, whatever the body says.
            questionDto.UserId = caller;
            questionDto.ModifiedBy = null;
            var question = await questionService.CreateQuestionAsync(questionDto);
            logger.LogTrace("Question created with title {title}", question.Title);
            return Ok(question);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while creating the question.");
            return StatusCode(500, e.Message);
        }
    }
    
    /// <summary>
    /// Retrieves all questions in the system with OData support.
    /// </summary>
    /// <remarks>
    /// Supported OData parameters include:
    /// <para><c>$filter</c>: Allows filtering questions by attributes (e.g., <c>$filter=Visibility eq 'public'</c>).</para>
    /// <para><c>$orderby</c>: Enables sorting questions (e.g., <c>$orderby=CreatedAt desc</c>).</para>
    /// <para><c>$select</c>: Retrieves only specific fields (e.g., <c>$select=Title,CreatedAt</c>).</para>
    /// <para><c>$expand</c>: Includes related entities, such as user details (e.g., <c>$expand=User</c>).</para>
    /// </remarks>
    /// <returns>
    /// <c>200 OK</c>: Returns a list of questions.<br/>
    /// <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [Route("All")]
    [HttpGet]
    [EnableQuery]
    public async Task<IActionResult> GetQuestions()
    {
        try
        {
            var questions = await questionService.GetQuestionsAsync();
            return Ok(questions);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while getting questions.");
            return StatusCode(500, e.Message);
        }
    }
    
    /// <summary>
    /// Searches the questions with typed criteria (text, dates, statuses, categories) and paging.
    /// </summary>
    /// <param name="request">The search criteria, bound from the query string.</param>
    /// <returns>
    /// <c>200 OK</c>: Returns a page of questions with the total count.<br/>
    /// <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [Route("Search")]
    [HttpGet]
    public async Task<IActionResult> SearchQuestions([FromQuery] QuestionSearchRequest request)
    {
        try
        {
            return Ok(await questionService.SearchQuestionsAsync(request));
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while searching questions.");
            return StatusCode(500, e.Message);
        }
    }

    /// <summary>
    /// Retrieves a question by its unique identifier.
    /// </summary>
    /// <param name="id">The ID of the question.</param>
    /// <returns>
    /// <c>200 OK</c>: Returns the question details.<br/>
    /// <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetQuestion(Guid id)
    {
        try
        {
            var question = await questionService.GetQuestionByIdAsync(id);
            return Ok(question);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while getting the question.");
            return StatusCode(500, e.Message);
        }
    }
    
    /// <summary>
    /// Updates an existing question in the system.
    /// </summary>
    /// <param name="id">The ID of the question to update.</param>
    /// <param name="questionDto">The updated question data.</param>
    /// <returns>
    /// <c>200 OK</c>: If the update was successful.<br/>
    /// <c>404 Not Found</c>: If the question with the specified ID does not exist.<br/>
    /// <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpPut("Update/{id}")]
    public async Task<IActionResult> UpdateQuestion(Guid id, QuestionRequest questionDto)
    {
        try
        {
            if (Request.GetCallerId() is not { } caller) return Unauthorized();

            var decision = await access.CanEditQuestionAsync(caller, id);
            if (decision != AccessDecision.Allowed) return decision.ToFailure(this);

            questionDto.UserId = caller;
            questionDto.ModifiedBy = caller;
            var result = await questionService.UpdateQuestionAsync(id, questionDto);
            return result ? Ok() : NotFound();
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while updating the question.");
            return StatusCode(500, e.Message);
        }
    }
    
    /// <summary>
    /// Deletes a question from the system by its unique identifier.
    /// </summary>
    /// <param name="id">The ID of the question to delete.</param>
    /// <returns>
    /// <c>200 OK</c>: If the deletion was successful.<br/>
    /// <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> DeleteQuestion(Guid id)
    {
        try
        {
            if (Request.GetCallerId() is not { } caller) return Unauthorized();

            var decision = await access.CanDeleteQuestionAsync(caller, id);
            if (decision != AccessDecision.Allowed) return decision.ToFailure(this);

            var result = await questionService.DeleteQuestionAsync(id);
            return Ok(result);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while deleting the question.");
            return StatusCode(500, e.Message);
        }
    }
}