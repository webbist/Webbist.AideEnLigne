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
/// Represents the response model for an answer from the API.
/// </summary>
public class AnswerApiResponse
{
    /// <summary>
    /// Gets or sets the unique identifier of the answer.
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Gets or sets the unique identifier of the question to which the answer belongs.
    /// </summary>
    public QuestionApiResponse Question { get; set; }
    
    /// <summary>
    /// Gets or sets the user who submitted the answer.
    /// </summary>
    public UserApiResponse User { get; set; }
    
    /// <summary>
    /// Gets or sets the full content of the answer.
    /// </summary>
    public string Content { get; set; }
    
    /// <summary>
    /// Gets or sets the status of the answer, indicating whether it is <c>Official</c>, <c>Pending</c> or <c>Archived</c>.
    /// </summary>
    public string Status { get; set; }
    
    /// <summary>
    /// Gets or sets the date and time the answer was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Gets or sets the date and time the answer was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the file attached to the answer.
    /// </summary>
    public string AttachmentName { get; set; }
    
    /// <summary>
    /// Gets or sets the number of votes received for the answer.
    /// </summary>
    public int VoteCount { get; set; }
    
    /// <summary>
    /// Gets or sets a value indicating whether the user has voted for this answer.
    /// </summary>
    public bool HasVoted { get; set; }
}