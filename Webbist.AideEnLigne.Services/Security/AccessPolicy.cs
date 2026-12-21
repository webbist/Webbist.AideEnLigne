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

using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Data.Repositories;

namespace Webbist.AideEnLigne.Services.Security;

/// <summary>
/// Outcome of an access check.
/// </summary>
public enum AccessDecision
{
    /// <summary>
    /// The caller may proceed.
    /// </summary>
    Allowed,

    /// <summary>
    /// The targeted item does not exist.
    /// </summary>
    NotFound,

    /// <summary>
    /// The caller may not do this.
    /// </summary>
    Forbidden
}

/// <summary>
/// Decides who may change or remove questions and answers: only the author edits his own items; the author or an
/// administrator may delete them; only an administrator marks an answer official. The role always comes from the
/// database, never from the request.
/// </summary>
/// <param name="questions">Question repository.</param>
/// <param name="answers">Answer repository.</param>
/// <param name="users">User repository.</param>
public class AccessPolicy(IQuestionRepository questions, IAnswerRepository answers, IUserRepository users)
{
    /// <summary>
    /// Only the author may edit a question.
    /// </summary>
    /// <param name="callerId">The caller.</param>
    /// <param name="questionId">The question.</param>
    public async Task<AccessDecision> CanEditQuestionAsync(Guid callerId, Guid questionId)
    {
        var authorId = (await questions.GetQuestionByIdAsync(questionId))?.UserId;
        return authorId == null ? AccessDecision.NotFound : OnlyAuthor(callerId, authorId.Value);
    }

    /// <summary>
    /// The author or an administrator may delete a question.
    /// </summary>
    /// <param name="callerId">The caller.</param>
    /// <param name="questionId">The question.</param>
    public async Task<AccessDecision> CanDeleteQuestionAsync(Guid callerId, Guid questionId)
    {
        var authorId = (await questions.GetQuestionByIdAsync(questionId))?.UserId;
        return authorId == null ? AccessDecision.NotFound : await AuthorOrAdminAsync(callerId, authorId.Value);
    }

    /// <summary>
    /// Only the author may edit an answer.
    /// </summary>
    /// <param name="callerId">The caller.</param>
    /// <param name="answerId">The answer.</param>
    public async Task<AccessDecision> CanEditAnswerAsync(Guid callerId, Guid answerId)
    {
        var authorId = await answers.GetAuthorIdAsync(answerId);
        return authorId == null ? AccessDecision.NotFound : OnlyAuthor(callerId, authorId.Value);
    }

    /// <summary>
    /// The author or an administrator may delete an answer.
    /// </summary>
    /// <param name="callerId">The caller.</param>
    /// <param name="answerId">The answer.</param>
    public async Task<AccessDecision> CanDeleteAnswerAsync(Guid callerId, Guid answerId)
    {
        var authorId = await answers.GetAuthorIdAsync(answerId);
        return authorId == null ? AccessDecision.NotFound : await AuthorOrAdminAsync(callerId, authorId.Value);
    }

    /// <summary>
    /// Only an administrator may change the status of an answer (official or not).
    /// </summary>
    /// <param name="callerId">The caller.</param>
    public async Task<AccessDecision> CanChangeAnswerStatusAsync(Guid callerId) =>
        await IsAdminAsync(callerId) ? AccessDecision.Allowed : AccessDecision.Forbidden;

    private static AccessDecision OnlyAuthor(Guid callerId, Guid authorId) =>
        callerId == authorId ? AccessDecision.Allowed : AccessDecision.Forbidden;

    private async Task<AccessDecision> AuthorOrAdminAsync(Guid callerId, Guid authorId) =>
        callerId == authorId || await IsAdminAsync(callerId) ? AccessDecision.Allowed : AccessDecision.Forbidden;

    private async Task<bool> IsAdminAsync(Guid callerId)
    {
        var user = await users.GetUserByIdAsync(callerId);
        return string.Equals(user?.Role, nameof(Role.Admin), StringComparison.OrdinalIgnoreCase);
    }
}
