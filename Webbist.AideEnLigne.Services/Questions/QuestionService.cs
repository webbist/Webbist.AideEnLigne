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

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Data.Repositories;
using Webbist.AideEnLigne.Services.Files;
using Webbist.AideEnLigne.Services.Notifications;
using Webbist.AideEnLigne.Services.Security;
using Webbist.AideEnLigne.Services.Users;

namespace Webbist.AideEnLigne.Services.Questions
{
    /// <inheritdoc/>
    public class QuestionService(IQuestionRepository questionRepository, Notification notification, ICategoryRepository categoryRepository, AttachmentCleaner attachmentCleaner) : IQuestionService
    {
        #region Methods
        /// <summary>
        /// Creates a new question in the system.
        /// </summary>
        /// <remarks>
        /// Ensures that the question is properly structured and stored,
        /// making it available for users based on its visibility settings.
        /// </remarks>
        /// <param name="questionRequest">The <see cref="QuestionRequest"/> containing question details.</param>
        /// <returns>
        /// A <see cref="QuestionResponse"/> representing the created question.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the question title exceeds <see cref="QuestionRequest.TitleMaxLength"/> characters 
        /// or the content exceeds <see cref="QuestionRequest.ContentMaxLength"/> characters.
        /// </exception>
        public async Task<QuestionResponse> CreateQuestionAsync(QuestionRequest questionRequest)
        {
            if (questionRequest.Title.Length > QuestionRequest.TitleMaxLength)
            {
                throw new ArgumentException($"Question title exceeds the maximum character limit of {QuestionRequest.TitleMaxLength}.");
            }

            if (questionRequest.Content.Length > QuestionRequest.ContentMaxLength)
            {
                throw new ArgumentException($"Question content exceeds the maximum character limit of {QuestionRequest.ContentMaxLength}.");
            }

            AttachmentRules.EnsureEmptyOrValid(questionRequest.AttachmentName);

            var categories = new List<Category>();
            foreach (var catName in questionRequest.Categories.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var existing = await categoryRepository.GetCategoryByNameAsync(catName);
                categories.Add(existing ?? new Category
                {
                    Id = Guid.NewGuid(),
                    Name = catName
                });
            }

            var question = new Question
            {
                Id = Guid.NewGuid(),
                UserId = questionRequest.UserId,
                Title = questionRequest.Title,
                Content = ContentSanitizer.Sanitize(questionRequest.Content),
                CreatedAt = DateTime.UtcNow,
                Visibility = questionRequest.Visibility.ToString(),
                Status = questionRequest.Status,
                AttachmentName = questionRequest.AttachmentName,
                Categories = categories
            };

            var createdQuestion = await questionRepository.CreateQuestionAsync(question);

            await notification.SendEmailOnCreate(createdQuestion);

            return new QuestionResponse
            {
                Title = createdQuestion.Title,
                Content = createdQuestion.Content,
                CreatedAt = createdQuestion.CreatedAt,
                Visibility = createdQuestion.Visibility,
                Status = createdQuestion.Status,
                AttachmentName = createdQuestion.AttachmentName,
                Categories = [.. createdQuestion.Categories.Select(c => c.Name)],
            };
        }

        /// <summary>
        /// Retrieves all questions in the system, including user information.
        /// </summary>
        /// <returns>
        /// An <see cref="IQueryable{T}"/> of <see cref="QuestionResponse"/> containing the questions.
        /// </returns>
        public async Task<IQueryable<QuestionResponse>> GetQuestionsAsync()
        {
            var questions = await questionRepository.GetQuestions();
            return questions.Select(ToResponse);
        }

        /// <summary>
        /// Searches the questions with typed criteria and returns one page of results with the total count.
        /// </summary>
        /// <param name="request">The search criteria and paging.</param>
        /// <returns>A <see cref="PagedResponse{T}"/> of <see cref="QuestionResponse"/>.</returns>
        public async Task<PagedResponse<QuestionResponse>> SearchQuestionsAsync(QuestionSearchRequest request)
        {
            var filtered = QuestionSearch.Apply(await questionRepository.GetQuestions(), request);

            var pageSize = Math.Clamp(request.PageSize, 1, QuestionSearchRequest.MaxPageSize);
            var page = Math.Max(request.Page, 1);

            var totalCount = await filtered.CountAsync();
            var items = await filtered.Skip((page - 1) * pageSize)
                                      .Take(pageSize)
                                      .Select(ToResponse)
                                      .ToListAsync();

            return new PagedResponse<QuestionResponse> { Items = items, TotalCount = totalCount };
        }

        private static readonly Expression<Func<Question, QuestionResponse>> ToResponse = q => new QuestionResponse
        {
            Id = q.Id,
            User = new UserResponse
            {
                Id = q.User.Id,
                Firstname = q.User.Firstname,
                Lastname = q.User.Lastname,
                Photo = q.User.Photo,
                Club = q.User.Club,
                Microsite = q.User.Microsite
            },
            Title = q.Title,
            Content = q.Content,
            CreatedAt = q.CreatedAt,
            Visibility = q.Visibility,
            UpdatedAt = q.UpdatedAt,
            Status = q.Status,
            AttachmentName = q.AttachmentName,
            Categories = q.Categories.Select(c => c.Name).ToList()
        };

        /// <summary>
        /// Retrieves a question by its unique identifier including the user who submitted it.
        /// </summary>
        /// <param name="id">The ID of the question.</param>
        /// <returns>The <see cref="QuestionResponse"/> if found; otherwise, <c>null</c>.</returns>
        public async Task<QuestionResponse> GetQuestionByIdAsync(Guid id)
        {
            var question = await questionRepository.GetQuestionByIdAsync(id);
            if (question != null)
            {
                return new QuestionResponse
                {
                    Id = question.Id,
                    User = new UserResponse
                    {
                        Id = question.User.Id,
                        Firstname = question.User.Firstname,
                        Lastname = question.User.Lastname,
                        Photo = question.User.Photo,
                        Club = question.User.Club,
                        Microsite = question.User.Microsite
                    },
                    Title = question.Title,
                    Content = question.Content,
                    CreatedAt = question.CreatedAt,
                    Visibility = question.Visibility,
                    UpdatedAt = question.UpdatedAt,
                    Status = question.Status,
                    AttachmentName = question.AttachmentName,
                    Categories = [.. question.Categories.Select(c => c.Name)]
                };
            }
            return null;
        }

        /// <summary>
        /// Updates an existing question in the system.
        /// </summary>
        /// <param name="id">The ID of the question to update.</param>
        /// <param name="questionRequest">The <see cref="QuestionRequest"/> containing updated question details.</param>
        /// <returns>
        /// A <c>bool</c> indicating whether the update was successful or not.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the question title exceeds <see cref="QuestionRequest.TitleMaxLength"/> characters
        /// or the content exceeds <see cref="QuestionRequest.ContentMaxLength"/> characters.
        /// </exception>
        public async Task<bool> UpdateQuestionAsync(Guid id, QuestionRequest questionRequest)
        {
            if (questionRequest.Title.Length > QuestionRequest.TitleMaxLength)
            {
                throw new ArgumentException($"Question title exceeds the maximum character limit of {QuestionRequest.TitleMaxLength}.");
            }

            if (questionRequest.Content.Length > QuestionRequest.ContentMaxLength)
            {
                throw new ArgumentException($"Question content exceeds the maximum character limit of {QuestionRequest.ContentMaxLength}.");
            }

            AttachmentRules.EnsureEmptyOrValid(questionRequest.AttachmentName);
            var previousAttachment = (await questionRepository.GetQuestionByIdAsync(id))?.AttachmentName;

            var question = new Question
            {
                Id = id,
                UserId = questionRequest.UserId,
                Title = questionRequest.Title,
                Content = ContentSanitizer.Sanitize(questionRequest.Content),
                UpdatedAt = DateTime.UtcNow,
                Visibility = questionRequest.Visibility.ToString(),
                AttachmentName = questionRequest.AttachmentName,
                ModifiedBy = questionRequest.ModifiedBy,
                Categories = [.. questionRequest.Categories.Select(c => new Category
                {
                    Name = c
                })]
            };
            var result = await questionRepository.UpdateQuestionAsync(question);
            if (result)
            {
                if (previousAttachment != question.AttachmentName)
                    await attachmentCleaner.DeleteIfUnusedAsync([previousAttachment]);
                await notification.SendEmailOnUpdateQuestion(question);
            }
            return result;
        }

        /// <summary>
        /// Deletes a question from the system.
        /// </summary>
        /// <param name="id">The ID of the question to delete.</param>
        /// <returns>
        /// A <c>bool</c> indicating whether the deletion was successful or not (<c>true</c> if successful, <c>false</c> otherwise).
        /// </returns>
        public async Task<bool> DeleteQuestionAsync(Guid id)
        {
            var attachments = await questionRepository.GetAttachmentNamesAsync(id);
            var deleted = await questionRepository.DeleteQuestionAsync(id);
            if (deleted)
                await attachmentCleaner.DeleteIfUnusedAsync(attachments);
            return deleted;
        }
        #endregion
    }
}