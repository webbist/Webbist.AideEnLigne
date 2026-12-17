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

using Webbist.AideEnLigne.UI.Blazor.Routing;
using Webbist.AideEnLigne.UI.Blazor.Models;

namespace Webbist.AideEnLigne.UI.Blazor.HttpClients;

/// <summary>
/// Represents the client responsible for communicating with the API to retrieve user data.
/// </summary>
/// <param name="http"><c>HttpClient</c> instance used for making API requests.</param>
public class UserHttpClient(HttpClient http)
{
    /// <summary>
    /// Looks up a user by ID, distinguishing an unknown user from a technical failure.
    /// </summary>
    /// <remarks>
    /// Used at sign-in, where a failure must never be mistaken for "user not found" (no duplicate creation).
    /// </remarks>
    /// <param name="id">The ID of the user (the <c>sub</c> issued by the identity provider).</param>
    /// <returns>A <see cref="UserViewModel"/>, or <c>null</c> if the API answers <c>404</c>.</returns>
    /// <exception cref="HttpRequestException">Thrown on any other non-success response or network error.</exception>
    public async Task<UserViewModel> FindUserByIdAsync(Guid id)
    {
        using var response = await http.GetAsync(UserApiRouting.GetUserByIdRoute(id));
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<UserApiResponse>();
        return result == null
            ? null
            : new UserViewModel
            {
                Id = result.Id,
                Fullname = result.Firstname + " " + result.Lastname,
                Email = result.Email,
                Photo = result.Photo,
                Club = result.Club,
                Microsite = result.Microsite,
                Role = Enum.Parse<Role>(result.Role, true)
            };
    }

    /// <summary>
    /// Updates a user's profile (never the role, which is managed in AEL only).
    /// </summary>
    /// <param name="profile">The profile data issued by the identity provider and the eligibility API.</param>
    /// <returns><c>true</c> if the profile was updated; otherwise, <c>false</c>.</returns>
    public async Task<bool> UpdateUserProfileAsync(UserProfileApiRequest profile)
    {
        try
        {
            var response = await http.PutAsJsonAsync(UserApiRouting.UpdateProfileRoute, profile);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error updating user profile: {e.GetType().Name}");
            return false;
        }
    }

    /// <summary>
    /// Creates a new user in the system.
    /// </summary>
    /// <param name="user">The user details to create.</param>
    /// <returns><c>true</c> if the user was created successfully, <c>false</c> otherwise.</returns>
    public async Task<bool> CreateUser(UserApiRequest user)
    {
        try
        {
            var response = await http.PostAsJsonAsync(UserApiRouting.CreateRoute, user);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error creating user: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Retrieves a user's profile information by ID.
    /// </summary>
    /// <param name="id">The ID of the user to retrieve.</param>
    /// <returns>A <see cref="UserViewModel"/> containing user details, or <c>null</c> if not found.</returns>
    public async Task<UserViewModel> GetUserByIdAsync(Guid id)
    {
        try
        {
            var result = await http.GetFromJsonAsync<UserApiResponse>(UserApiRouting.GetUserByIdRoute(id));
            if (result != null)
                return new UserViewModel
                {
                    Id = result.Id,
                    Fullname = result.Firstname + " " + result.Lastname,
                    Email = result.Email,
                    Photo = result.Photo,
                    Club = result.Club,
                    Microsite = result.Microsite,
                    Role = Enum.Parse<Role>(result.Role, true)
                };
            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error retrieving user: {e.Message}");
            return null;
        }
    }
    
    /// <summary>
    /// Retrieves the notification preferences for a user by their ID.
    /// </summary>
    /// <param name="id">The ID of the user whose notification preferences to retrieve.</param>
    /// <returns>
    /// A <see cref="NotificationPreferenceRequest"/> containing the user's notification preferences, or <c>null</c> if not found.
    /// </returns>
    public async Task<NotificationPreferenceRequest> GetNotificationPreferences(Guid id)
    {
        try
        {
            var result = await http.GetFromJsonAsync<NotificationPreferenceRequest>(UserApiRouting.GetNotificationPreferencesRoute(id));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error retrieving notification preference: {e.Message}");
            return null;
        }
    }
    
    /// <summary>
    /// Updates the notification preferences for a user.
    /// </summary>
    /// <param name="notificationPreference">The <see cref="NotificationPreferenceRequest"/> containing the updated notification preferences.</param>
    /// <returns>
    /// <c>true</c> if the update was successful; otherwise, <c>false</c>.
    /// </returns>
    public async Task<bool> UpdateNotificationPreferences(NotificationPreferenceRequest notificationPreference)
    {
        try
        {
            var response = await http.PutAsJsonAsync(UserApiRouting.UpdateNotificationPreferencesRoute, notificationPreference);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error updating notification preference: {e.Message}");
            return false;
        }
    }
}