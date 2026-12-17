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

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Webbist.AideEnLigne.Data.Repositories;

namespace Webbist.AideEnLigne.API.Controllers;

/// <summary>
/// Represents the controller responsible for managing category-related API endpoints.
/// </summary>
/// <param name="categoryRepository">The repository responsible for category management.</param>
/// <param name="logger">The logging service.</param>
[ApiController]
[Route("v1/[controller]")]
public class CategoryController(ICategoryRepository categoryRepository, ILogger<AnswerController> logger) : ControllerBase
{
    /// <summary>
    /// Retrieves all categories in the system with OData support.
    /// </summary>
    /// <returns>
    /// <c>200 OK</c>: Returns a list of categories.<br/>
    /// <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpGet]
    [EnableQuery]
    public async Task<IActionResult> GetAllCategories()
    {
        try
        {
            var categories = await categoryRepository.GetCategoriesAsync();
            return Ok(categories);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while retrieving categories.");
            return StatusCode(500, e.Message);
        }
    }
}