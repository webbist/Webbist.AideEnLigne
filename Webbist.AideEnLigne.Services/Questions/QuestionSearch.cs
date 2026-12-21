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

namespace Webbist.AideEnLigne.Services.Questions
{
    /// <summary>
    /// Translates a <see cref="QuestionSearchRequest"/> into a typed query: values are always passed as parameters,
    /// never concatenated into a query string.
    /// </summary>
    public static class QuestionSearch
    {
        /// <summary>
        /// Applies the filters of the request and orders the questions from newest to oldest.
        /// </summary>
        /// <param name="questions">The questions to filter.</param>
        /// <param name="request">The search criteria.</param>
        /// <returns>The filtered and ordered questions, before paging.</returns>
        public static IQueryable<Question> Apply(IQueryable<Question> questions, QuestionSearchRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.Visibility))
            {
                var visibility = request.Visibility.Trim();
                questions = questions.Where(q => q.Visibility == visibility);
            }

            if (!string.IsNullOrWhiteSpace(request.Query))
            {
                var term = request.Query.Trim();
                questions = questions.Where(q => q.Title.Contains(term) || q.Content.Contains(term));
            }

            if (request.From.HasValue)
            {
                var from = request.From.Value.Date;
                questions = questions.Where(q => q.CreatedAt >= from);
            }

            if (request.To.HasValue)
            {
                var beforeNextDay = request.To.Value.Date.AddDays(1);
                questions = questions.Where(q => q.CreatedAt < beforeNextDay);
            }

            if (request.Statuses is { Count: > 0 })
            {
                var statuses = request.Statuses;
                questions = questions.Where(q => statuses.Contains(q.Status));
            }

            if (request.Categories is { Count: > 0 })
            {
                var categories = request.Categories;
                questions = questions.Where(q => q.Categories.Any(c => categories.Contains(c.Name)));
            }

            return questions.OrderByDescending(q => q.CreatedAt);
        }
    }
}
