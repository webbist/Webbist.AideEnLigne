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

using System.ComponentModel.DataAnnotations;
using Webbist.AideEnLigne.UI.Blazor.DataAnnotations;

namespace Webbist.AideEnLigne.UI.Blazor.Models;

/// <summary>
/// Represents the request model for creating an answer from the UI.
/// </summary>
public class AnswerRequest
{
    /// <summary>
    /// Maximum allowed length for the content of the answer.
    /// </summary>
    public const int ContentMaxLength = 10000;
    
    /// <summary>
    /// Maximum allowed size for the attachment in bytes.
    /// </summary>
    public const int AttachmentMaxSize = 5 * 1024 * 1024;
    
    /// <summary>
    /// Gets or sets the unique identifier of the question to which the answer is being submitted.
    /// </summary>
    public Guid QuestionId { get; set; }
    
    /// <summary>
    /// Gets or sets the unique identifier of the user submitting the answer.
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// Gets or sets the full content of the answer.
    /// </summary>
    [Required(ErrorMessageResourceName = "ContentRequiredMessage", ErrorMessageResourceType = typeof(Resources.AnswerFormResources))]
    [HtmlRequired(ErrorMessageResourceName = "FormContentEmptyMessage", ErrorMessageResourceType = typeof(Resources.AnswerFormResources))]
    [StringLength(ContentMaxLength, ErrorMessageResourceName = "ContentMaxLengthMessage", ErrorMessageResourceType = typeof(Resources.AnswerFormResources))]
    public string Content { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the file attached to the answer.
    /// </summary>
    public string AttachmentName { get; set; }
}