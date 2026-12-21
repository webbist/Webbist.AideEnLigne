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

namespace Webbist.AideEnLigne.UI.Blazor.Routing;

/// <summary>
/// Defines the API endpoints used by the application for file-related operations.
/// </summary>
public class FileApiRouting
{
    /// <summary>
    /// API version used for routing.
    /// </summary>
    private const string Version = "v1";
    
    /// <summary>
    /// Base route for file operations.
    /// </summary>
    private const string Base = $"{Version}/files";
    
    /// <summary>
    /// Endpoint for uploading a file.
    /// </summary>
    public const string UploadFileRoute = $"{Base}/upload";
    
    /// <summary>
    /// Endpoint for downloading a file.
    /// </summary>
    public const string DownloadFileRoute = $"{Base}/download";

    /// <summary>
    /// Address, on this site, from which a signed-in user reads an attachment (the site fetches it from the API).
    /// </summary>
    public static string AttachmentUrl(string filename) => $"/files/{Uri.EscapeDataString(filename)}";
}