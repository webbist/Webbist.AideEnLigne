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

using Webbist.AideEnLigne.UI.Blazor.Routing;

namespace Webbist.AideEnLigne.UI.Blazor.HttpClients;

/// <summary>
/// Represents the client responsible for interacting with the File API.
/// </summary>
/// <param name="http"><c>HttpClient</c> instance used for sending requests.</param>
public class FileHttpClient(HttpClient http)
{
    /// <summary>
    /// Sends a request to upload a file to the server.
    /// </summary>
    /// <param name="formDataContent">The <c>HttpContent</c> containing the file data.</param>
    /// <returns>
    /// The <c>HttpResponseMessage</c> indicating the result of the upload operation.
    /// </returns>
    public async Task<HttpResponseMessage> UploadFileAsync(HttpContent formDataContent)
    {
        try
        {
            var result = await http.PostAsync(FileApiRouting.UploadFileRoute, formDataContent);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error uploading file: {e.Message}");
            return new HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.InternalServerError,
                Content = new StringContent(e.Message)
            };
        }
    }

    /// <summary>
    /// Fetches a file from the API.
    /// </summary>
    /// <param name="filename">The stored name of the file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The response of the API; the caller disposes it.</returns>
    public Task<HttpResponseMessage> DownloadFileAsync(string filename, CancellationToken cancellationToken = default) =>
        http.GetAsync(FileApiRouting.DownloadFileRoute + "/" + Uri.EscapeDataString(filename), cancellationToken);
}