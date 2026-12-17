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

namespace Webbist.AideEnLigne.UI.Blazor.Components.Enums;

/// <summary>
/// Represents the visibility of a question (<c>Public</c> or <c>Private</c>).
/// </summary>
public enum QuestionVisibility
{
    /// <summary>
    /// Indicates that the question is visible to all users.
    /// </summary>
    Public,
    
    /// <summary>
    /// Indicates that the question is only visible to the user who created it and the admin.
    /// </summary>
    Private
}