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
    /// Keeps attachments as files in a single folder.
    /// </summary>
    /// <param name="rootPath">The folder holding the attachments.</param>
    public class AttachmentStore(string rootPath) : IAttachmentStore
    {
        /// <inheritdoc/>
        public string GetPath(string name) =>
            AttachmentRules.IsValidName(name) ? Path.Combine(rootPath, name) : null;

        /// <inheritdoc/>
        public async Task<string> SaveAsync(Stream content, string extension)
        {
            if (!AttachmentRules.AllowedExtensions.Contains(extension))
                throw new ArgumentException("File extension not allowed.", nameof(extension));

            Directory.CreateDirectory(rootPath);

            var name = $"{Guid.NewGuid()}{extension}";
            await using var file = new FileStream(Path.Combine(rootPath, name), FileMode.CreateNew);
            await content.CopyToAsync(file);
            return name;
        }

        /// <inheritdoc/>
        public void Delete(string name)
        {
            var path = GetPath(name);
            if (path != null && File.Exists(path))
                File.Delete(path);
        }
    }
}
