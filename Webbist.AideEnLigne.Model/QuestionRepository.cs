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

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Data.Repositories;

namespace Webbist.AideEnLigne.Model
{
    /// <inheritdoc/>
    public class QuestionRepository(DataContext db, ILogger<QuestionRepository> logger) : IQuestionRepository
    {
        #region Methods
        /// <summary>
        /// Adds a new question to the database.
        /// </summary>
        /// <param name="question">The <see cref="Question"/> entity to add.</param>
        /// <returns>The <see cref="Question"/> entity that was added.</returns>
        /// <exception cref="DbUpdateException">Thrown if an error occurs while saving the question to the database.</exception>
        public async Task<Question> CreateQuestionAsync(Question question)
        {
            try
            {
                var result = db.Questions.Add(question);
                await db.SaveChangesAsync();
                return result.Entity;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "An error occurred while adding a new question to the database.");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a question by its unique identifier including the user who submitted it.
        /// </summary>
        /// <param name="id">The ID of the question.</param>
        /// <returns>The <see cref="Question"/> entity if found; otherwise, <c>null</c>.</returns>
        /// <exception cref="InvalidOperationException">Thrown if multiple questions are found with the same ID.</exception>
        public async Task<Question> GetQuestionByIdAsync(Guid id)
        {
            try
            {
                return await db.Questions
                    .Include(q => q.User)
                    .Include(q => q.Categories)
                    .SingleOrDefaultAsync(q => q.Id == id);
            }
            catch (InvalidOperationException ex)
            {
                logger.LogError(ex, "An error occurred while getting a question.");
                throw new InvalidOperationException("Data integrity issue: multiple questions found with the same ID.", ex);
            }
        }

        /// <summary>
        /// Retrieves all questions from the database, allowing further filtering, sorting, and pagination.
        /// </summary>
        /// <returns>An <see cref="IQueryable{T}"/> representing the questions in the database.</returns>
        public async Task<IQueryable<Question>> GetQuestions()
        {
            return await Task.FromResult(db.Questions);
        }

        /// <summary>
        /// Updates an existing question in the database.
        /// </summary>
        /// <param name="question">The updated <see cref="Question"/> entity.</param>
        /// <returns><c>true</c> if the update was successful; otherwise, <c>false</c>.</returns>
        public async Task<bool> UpdateQuestionAsync(Question question)
        {
            try
            {
                var existingQuestion = await db.Questions
                    .Include(q => q.Categories)
                    .FirstOrDefaultAsync(q => q.Id == question.Id);

                if (existingQuestion == null) return false;

                existingQuestion.UserId = question.UserId;
                existingQuestion.Title = question.Title;
                existingQuestion.Content = question.Content;
                existingQuestion.UpdatedAt = question.UpdatedAt;
                existingQuestion.Visibility = question.Visibility;
                existingQuestion.AttachmentName = question.AttachmentName;
                existingQuestion.ModifiedBy = question.ModifiedBy;

                var updatedCategoryNames = question.Categories
                    .Select(c => c.Name.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var newCategories = new List<Category>();

                foreach (var name in updatedCategoryNames)
                {
                    var existing = await db.Categories
                        .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());

                    if (existing != null)
                    {
                        newCategories.Add(existing);
                    }
                    else
                    {
                        var newCat = new Category { Id = Guid.NewGuid(), Name = name };
                        db.Categories.Add(newCat);
                        newCategories.Add(newCat);
                    }
                }

                existingQuestion.Categories.Clear();
                foreach (var category in newCategories)
                {
                    existingQuestion.Categories.Add(category);
                }

                return await db.SaveChangesAsync() > 0;
            }
            catch (DbUpdateException e)
            {
                logger.LogError(e, "An error occurred while updating the question.");
                throw;
            }
        }

        /// <summary>
        /// Deletes a question from the database.
        /// </summary>
        /// <param name="id">The ID of the question to delete.</param>
        /// <returns><c>true</c> if the deletion was successful; otherwise, <c>false</c>.</returns>
        public async Task<bool> DeleteQuestionAsync(Guid id)
        {
            var question = await db.Questions.FindAsync(id);
            if (question == null)
            {
                logger.LogInformation("Delete request for question with ID {Id}, but it does not exist.", id);
                return true;
            }
            db.Questions.Remove(question);
            return await db.SaveChangesAsync() == 1;
        }

        /// <summary>
        /// Lists the attachment names of a question and of all its answers.
        /// </summary>
        /// <param name="questionId">The ID of the question.</param>
        /// <returns>The non-empty attachment names.</returns>
        public async Task<List<string>> GetAttachmentNamesAsync(Guid questionId)
        {
            var ofQuestion = await db.Questions.Where(q => q.Id == questionId).Select(q => q.AttachmentName).ToListAsync();
            var ofAnswers = await db.Answers.Where(a => a.QuestionId == questionId).Select(a => a.AttachmentName).ToListAsync();
            return [.. ofQuestion.Concat(ofAnswers).Where(n => !string.IsNullOrEmpty(n))];
        }

        /// <summary>
        /// Among the given attachment names, finds those still referenced by a question or an answer.
        /// </summary>
        /// <param name="names">The attachment names to look for.</param>
        /// <returns>The names that are still in use.</returns>
        public async Task<HashSet<string>> GetUsedAttachmentNamesAsync(IEnumerable<string> names)
        {
            var wanted = names.ToList();
            var inQuestions = await db.Questions.Where(q => wanted.Contains(q.AttachmentName)).Select(q => q.AttachmentName).ToListAsync();
            var inAnswers = await db.Answers.Where(a => wanted.Contains(a.AttachmentName)).Select(a => a.AttachmentName).ToListAsync();
            return [.. inQuestions.Concat(inAnswers)];
        }
        #endregion
    }
}