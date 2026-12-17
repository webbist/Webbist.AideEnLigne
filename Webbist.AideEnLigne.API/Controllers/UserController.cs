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

using Webbist.AideEnLigne.Services.Users;
using Microsoft.AspNetCore.Mvc;

namespace Webbist.AideEnLigne.API.Controllers;

/// <summary>
/// Represents the API controller for user-related operations.
/// </summary>
/// <param name="userService">The service responsible for user management.</param>
/// <param name="logger">The logger.</param>
[ApiController]
[Route("v1/[controller]")]
public class UserController(IUserService userService, ILogger<UserController> logger) : ControllerBase
{
    /// <summary>
    /// Retrieves user details based on the provided email.
    /// </summary>
    /// <param name="email">The email address of the user to retrieve.</param>
    /// <returns>
    /// - <c>200 OK</c>: Returns the user data if found.<br/>
    /// - <c>404 Not Found</c>: If no user is associated with the given email.<br/>
    /// - <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpGet("{email}")]
    public async Task<IActionResult> GetUser(string email)
    {
        try
        {
            var user = await userService.GetUserByEmailAsync(email);
            if (user == null)
            {
                logger.LogWarning("User with email {email} not found.", email);
                return NotFound();
            }
            logger.LogTrace("User found with email {email}", email);
            return Ok(user);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while getting the user.");
            return StatusCode(500, e.Message);
        }
    }
    
    /// <summary>
    /// Creates a new user in the system.
    /// </summary>
    /// <remarks>
    /// Ensures the user follows platform policies before saving it to the database.
    /// The request carries no role: a new user is always <c>user</c>; admins are set directly in the database.
    /// </remarks>
    /// <param name="user">The user data submitted by the user.</param>
    /// <returns>
    /// - <c>200 OK</c>: Returns the created user details.<br/>
    /// - <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [Route("Create")]
    [HttpPost]
    public async Task<IActionResult> CreateUser(UserRequest user)
    {
        try
        {
            var newUser = await userService.CreateUserAsync(user);
            logger.LogTrace("User created with email {email}", newUser.Email);
            return Ok(newUser);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while creating the user.");
            return StatusCode(500, e.Message);
        }
    }
    
    /// <summary>
    /// Retrieves user details based on the provided ID.
    /// </summary>
    /// <param name="id">The ID of the user to retrieve.</param>
    /// <returns>
    /// - <c>200 OK</c>: Returns the user data if found.<br/>
    /// - <c>404 Not Found</c>: If no user is associated with the given ID.<br/>
    /// - <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        try
        {
            var user = await userService.GetUserByIdAsync(id);
            if (user == null)
            {
                logger.LogWarning("User with ID {id} not found.", id);
                return NotFound();
            }
            logger.LogTrace("User found with ID {id}", id);
            return Ok(user);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while getting the user.");
            return StatusCode(500, e.Message);
        }
    }
    
    /// <summary>
    /// Updates the profile of a user (name, club, microsite, photo, email), never the role.
    /// </summary>
    /// <param name="user">The profile data.</param>
    /// <returns>
    /// - <c>200 OK</c>: The profile has been updated.<br/>
    /// - <c>404 Not Found</c>: If the user does not exist.<br/>
    /// - <c>500 Internal Server Error</c>: If an unexpected error occurs.
    /// </returns>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateUserProfile(UserRequest user)
    {
        try
        {
            var result = await userService.UpdateUserProfileAsync(user);
            return result ? Ok() : NotFound();
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while updating the user's profile.");
            return StatusCode(500, e.Message);
        }
    }

    [HttpGet("notifications/{id:guid}")]
    public async Task<IActionResult> GetUserNotificationPreferences(Guid id)
    {
        try
        {
            var preferences = await userService.GetUserNotificationPreferencesAsync(id);
            if (preferences == null)
            {
                logger.LogWarning("Notification preferences for user with ID {id} not found.", id);
                return NotFound();
            }
            logger.LogTrace("Notification preferences found for user with ID {id}", id);
            return Ok(preferences);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while getting the user's notification preferences.");
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpPut("notifications")]
    public async Task<IActionResult> UpdateUserNotificationPreferences(NotificationPreferenceRequest preferences)
    {
        try
        {
            var result = await userService.UpdateUserNotificationPreferencesAsync(preferences);
            return result ? Ok() : NotFound();
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while updating the user's notification preferences.");
            return StatusCode(500, e.Message);
        }
    }
}