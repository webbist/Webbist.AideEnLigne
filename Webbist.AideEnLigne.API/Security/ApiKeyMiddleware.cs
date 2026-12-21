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

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Webbist.AideEnLigne.API.Security;

/// <summary>
/// Refuses every request that does not carry the shared API key in the <c>X-Api-Key</c> header.
/// </summary>
/// <remarks>
/// The API is not meant to be reached by browsers: only the web site calls it, with the key it shares with the API.
/// </remarks>
public sealed class ApiKeyMiddleware(RequestDelegate next, IOptions<ApiKeyOptions> options)
{
    /// <summary>
    /// Name of the header carrying the key.
    /// </summary>
    public const string HeaderName = "X-Api-Key";

    private readonly byte[] _expected = SHA256.HashData(Encoding.UTF8.GetBytes(options.Value.Key));

    /// <summary>
    /// Lets the request through only if its key matches.
    /// </summary>
    /// <param name="context">The current request.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsKeyValid(context.Request.Headers[HeaderName].ToString()))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await next(context);
    }

    private bool IsKeyValid(string provided)
    {
        if (string.IsNullOrEmpty(provided)) return false;

        // Hashing first gives both sides the same length, then the comparison takes the same time whatever the content.
        return CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(provided)), _expected);
    }
}
