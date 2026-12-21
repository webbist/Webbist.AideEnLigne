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

namespace Webbist.AideEnLigne.Data.Repositories
{
    /// <summary>
    /// Represents the repository interface for managing question-related database operations.
    /// </summary>
    /// <remarks>
    /// Abstracts the data access layer to maintain separation of concerns 
    /// and prevent direct interaction between business logic and the database.
    /// </remarks>
    public interface IQuestionRepository
    {
        /// <summary>
        /// Adds a new question to the database.
        /// </summary>
        /// <param name="question">The <see cref="Question"/> entity to add.</param>
        /// <returns>The <see cref="Question"/> entity that was added.</returns>
        Task<Question> CreateQuestionAsync(Question question);
    
        /// <summary>
        /// Retrieves a question by its unique identifier including the user who submitted it.
        /// </summary>
        /// <param name="id">The ID of the question.</param>
        /// <returns>The <see cref="Question"/> entity if found; otherwise, <c>null</c>.</returns>
        /// <exception cref="InvalidOperationException">Thrown if multiple questions are found with the same ID.</exception>
        Task<Question> GetQuestionByIdAsync(Guid id);
    
        /// <summary>
        /// Retrieves all questions from the database, allowing further filtering, sorting, and pagination.
        /// </summary>
        /// <returns>An <see cref="IQueryable{T}"/> representing the questions in the database.</returns>
        Task<IQueryable<Question>> GetQuestions();
    
        /// <summary>
        /// Updates an existing question in the database.
        /// </summary>
        /// <param name="question">The updated <see cref="Question"/> entity.</param>
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        Task<bool> UpdateQuestionAsync(Question question);
    
        /// <summary>
        /// Deletes a question from the database.
        /// </summary>
        /// <param name="id">The ID of the question to delete.</param>
        /// <returns><c>true</c> if the deletion was successful; otherwise, <c>false</c>.</returns>
        Task<bool> DeleteQuestionAsync(Guid id);

        /// <summary>
        /// Lists the attachment names of a question and of all its answers.
        /// </summary>
        /// <param name="questionId">The ID of the question.</param>
        /// <returns>The non-empty attachment names.</returns>
        Task<List<string>> GetAttachmentNamesAsync(Guid questionId);

        /// <summary>
        /// Among the given attachment names, finds those still referenced by a question or an answer.
        /// </summary>
        /// <param name="names">The attachment names to look for.</param>
        /// <returns>The names that are still in use.</returns>
        Task<HashSet<string>> GetUsedAttachmentNamesAsync(IEnumerable<string> names);
    }
}