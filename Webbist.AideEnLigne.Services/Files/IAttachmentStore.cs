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

namespace Webbist.AideEnLigne.Services.Files
{
    /// <summary>
    /// The place where attachments are kept. All names go through <see cref="AttachmentRules"/> before touching the disk.
    /// </summary>
    public interface IAttachmentStore
    {
        /// <summary>
        /// Gets the full path of an attachment.
        /// </summary>
        /// <param name="name">The stored attachment name.</param>
        /// <returns>The path, or <c>null</c> if the name is not a valid attachment name.</returns>
        string GetPath(string name);

        /// <summary>
        /// Saves the content under a new generated name.
        /// </summary>
        /// <param name="content">The content to save.</param>
        /// <param name="extension">An extension listed in <see cref="AttachmentRules.AllowedExtensions"/>.</param>
        /// <returns>The generated name.</returns>
        /// <exception cref="ArgumentException">Thrown if the extension is not allowed.</exception>
        Task<string> SaveAsync(Stream content, string extension);

        /// <summary>
        /// Deletes an attachment; does nothing if the name is invalid or the file does not exist.
        /// </summary>
        /// <param name="name">The stored attachment name.</param>
        void Delete(string name);
    }
}
