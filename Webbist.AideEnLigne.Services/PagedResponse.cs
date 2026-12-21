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

namespace Webbist.AideEnLigne.Services
{
    /// <summary>
    /// A page of results along with the total number of matching items.
    /// </summary>
    /// <typeparam name="T">The type of the items.</typeparam>
    public class PagedResponse<T>
    {
        /// <summary>
        /// Gets or sets the items of the requested page.
        /// </summary>
        public IReadOnlyList<T> Items { get; set; } = [];

        /// <summary>
        /// Gets or sets the total number of items matching the search, across all pages.
        /// </summary>
        public int TotalCount { get; set; }
    }
}
