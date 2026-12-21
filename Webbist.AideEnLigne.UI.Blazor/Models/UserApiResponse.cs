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

namespace Webbist.AideEnLigne.UI.Blazor.Models;

/// <summary>
/// Represents the user data returned from the API for display in the UI.
/// </summary>
public class UserApiResponse
{
    /// <summary>
    /// Gets or sets the unique identifier of the user.
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Gets or sets the user's first name.
    /// </summary>
    public string Firstname { get; set; }
    
    /// <summary>
    /// Gets or sets the user's last name.
    /// </summary>
    public string Lastname { get; set; }
    
    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string Email { get; set; }
    
    /// <summary>
    /// Gets or sets the URL of the user's profile photo, if available.
    /// </summary>
    public string Photo { get; set; }

    /// <summary>
    /// Gets the photo to display: the user's photo, or the default photo when none is set.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string PhotoOrDefault => string.IsNullOrWhiteSpace(Photo) ? Authentication.AfterLoginProcessor.DefaultPhoto : Photo;
    
    /// <summary>
    /// Gets or sets the club to which the user is affiliated.
    /// </summary>
    public string Club { get; set; }
    
    /// <summary>
    /// Gets or sets the user's microsite URL.
    /// </summary>
    public string Microsite { get; set; }
    
    /// <summary>
    /// The user's role in the system (<c>admin</c> or <c>user</c>).
    /// </summary>
    public string Role { get; set; }
}