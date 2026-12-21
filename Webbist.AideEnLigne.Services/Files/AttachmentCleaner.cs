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

using Microsoft.Extensions.Logging;
using Webbist.AideEnLigne.Data.Repositories;

namespace Webbist.AideEnLigne.Services.Files
{
    /// <summary>
    /// Removes the files that no question or answer uses anymore.
    /// </summary>
    public class AttachmentCleaner(IAttachmentStore store, IQuestionRepository questionRepository, ILogger<AttachmentCleaner> logger)
    {
        /// <summary>
        /// Deletes the given attachments, except those still referenced by a question or an answer.
        /// </summary>
        /// <remarks>
        /// Meant to run after the database change succeeded: a failure here is logged and never reaches the caller,
        /// since the user action itself is already done.
        /// </remarks>
        /// <param name="names">The attachment names that were just detached.</param>
        public async Task DeleteIfUnusedAsync(IEnumerable<string> names)
        {
            try
            {
                var candidates = names.Where(AttachmentRules.IsValidName).Distinct().ToList();
                if (candidates.Count == 0) return;

                var stillUsed = await questionRepository.GetUsedAttachmentNamesAsync(candidates);
                foreach (var name in candidates.Where(n => !stillUsed.Contains(n)))
                    store.Delete(name);
            }
            catch (Exception e)
            {
                logger.LogWarning(e, "Unable to delete the attachments no longer in use.");
            }
        }
    }
}
