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

namespace Webbist.AideEnLigne.Services.Questions
{
    /// <summary>
    /// Criteria and paging of a question search.
    /// </summary>
    public class QuestionSearchRequest
    {
        /// <summary>
        /// The default number of questions per page.
        /// </summary>
        public const int DefaultPageSize = 20;

        /// <summary>
        /// The maximum number of questions per page.
        /// </summary>
        public const int MaxPageSize = 50;

        /// <summary>
        /// Gets or sets the visibility to match (<c>Public</c> or <c>Private</c>); ignored if empty.
        /// </summary>
        public string Visibility { get; set; }

        /// <summary>
        /// Gets or sets the text to look for in the title or the content; ignored if empty.
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets the first day (inclusive) of the creation date range.
        /// </summary>
        public DateTime? From { get; set; }

        /// <summary>
        /// Gets or sets the last day (inclusive) of the creation date range.
        /// </summary>
        public DateTime? To { get; set; }

        /// <summary>
        /// Gets or sets the accepted statuses; any status if empty.
        /// </summary>
        public List<string> Statuses { get; set; }

        /// <summary>
        /// Gets or sets the accepted category names; any category if empty.
        /// </summary>
        public List<string> Categories { get; set; }

        /// <summary>
        /// Gets or sets the 1-based page number.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets or sets the number of questions per page, capped at <see cref="MaxPageSize"/>.
        /// </summary>
        public int PageSize { get; set; } = DefaultPageSize;
    }
}
