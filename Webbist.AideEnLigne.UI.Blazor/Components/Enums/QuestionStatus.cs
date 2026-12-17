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
/// Represents the status of a question (<c>Open</c>, <c>Pending</c>, or <c>Resolved</c>).
/// </summary>
public enum QuestionStatus
{
    /// <summary>
    /// Indicates that the question is open and accepting answers.
    /// </summary>
    Open,
    
    /// <summary>
    /// Indicates that the question has an answer that is pending review or approval.
    /// </summary>
    Pending,
    
    /// <summary>
    /// Indicates that the question has been answered and the answer is official.
    /// </summary>
    Resolved
}