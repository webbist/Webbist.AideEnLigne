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
/// Represents the status of an answer.
/// </summary>
public enum AnswerStatus
{
    /// <summary>
    /// Indicates that the answer is pending review.
    /// </summary>
    Pending,
    
    /// <summary>
    /// Indicates that the answer is official and has been approved.
    /// </summary>
    Official,
    
    /// <summary>
    /// Indicates that the answer has been archived and is no longer active.
    /// </summary>
    Archived
}