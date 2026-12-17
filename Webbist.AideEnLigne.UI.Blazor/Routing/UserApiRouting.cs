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

namespace Webbist.AideEnLigne.UI.Blazor.Routing;

/// <summary>
/// Defines the API endpoints used by the application for user-related operations. 
/// </summary>
public static class UserApiRouting
{
    /// <summary>
    /// API version used for routing.
    /// </summary>
    private const string Version = "v1";
    
    /// <summary>
    /// Base route for users.
    /// </summary>
    private const string Base = $"{Version}/user";
    
    /// <summary>
    /// Endpoint for creating a new user with an ID provided by the application (the <c>sub</c> of the identity provider).
    /// </summary>
    public const string CreateRoute = $"{Base}/create";

    /// <summary>
    /// Endpoint for updating a user's profile (name, club, microsite, photo, email), never the role.
    /// </summary>
    public const string UpdateProfileRoute = $"{Base}/profile";
    
    /// <summary>
    /// Endpoint for retrieving a user by ID.
    /// </summary>
    /// <param name="id">The ID of the user to retrieve.</param>
    /// <returns>The route to get a user by ID.</returns>
    public static string GetUserByIdRoute(Guid id) => $"{Base}/{id}";
    
    /// <summary>
    /// Endpoint for retrieving the notification preferences of a user.
    /// </summary>
    /// <param name="id">The ID of the user whose notification preferences to retrieve.</param>
    /// <returns>
    /// The route to get the notification preferences of a user.
    /// </returns>
    public static string GetNotificationPreferencesRoute(Guid id) => $"{Base}/notifications/{id}";
    
    /// <summary>
    /// Endpoint for updating the notification preferences of a user.
    /// </summary>
    public const string UpdateNotificationPreferencesRoute = $"{Base}/notifications";
}