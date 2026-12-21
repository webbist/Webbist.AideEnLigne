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

using System.Text.RegularExpressions;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;

namespace Webbist.AideEnLigne.UI.Blazor.Hosting;

/// <summary>
/// Gives signed-in users access to attachments: the API is not reachable from a browser, so the site fetches the file for them.
/// </summary>
public static partial class FileEndpoints
{
    [GeneratedRegex(@"^[0-9a-fA-F]{8}(-[0-9a-fA-F]{4}){3}-[0-9a-fA-F]{12}\.[A-Za-z0-9]{3,4}\z")]
    private static partial Regex NamePattern();

    /// <summary>
    /// Tells whether a name looks like a stored attachment name; the API validates it again strictly.
    /// </summary>
    /// <param name="name">The requested name.</param>
    public static bool IsPlausibleName(string name) => !string.IsNullOrEmpty(name) && NamePattern().IsMatch(name);

    /// <summary>
    /// Maps <c>GET /files/{name}</c>, reserved to signed-in users.
    /// </summary>
    /// <param name="app">The application.</param>
    public static WebApplication MapAttachmentDownload(this WebApplication app)
    {
        app.MapGet("/files/{name}", DownloadAsync).RequireAuthorization();
        return app;
    }

    internal static async Task<IResult> DownloadAsync(string name, FileHttpClient files, HttpContext context)
    {
        if (!IsPlausibleName(name)) return Results.NotFound();

        using var response = await files.DownloadFileAsync(name, context.RequestAborted);
        if (!response.IsSuccessStatusCode) return Results.NotFound();

        // Le navigateur ne doit jamais interpréter un fichier comme une page.
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; sandbox";

        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
        var bytes = await response.Content.ReadAsByteArrayAsync(context.RequestAborted);
        return Results.File(bytes, contentType, name);
    }
}
