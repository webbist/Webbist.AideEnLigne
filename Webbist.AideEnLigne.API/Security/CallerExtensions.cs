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

using Microsoft.AspNetCore.Mvc;
using Webbist.AideEnLigne.Services.Security;

namespace Webbist.AideEnLigne.API.Security;

/// <summary>
/// Who is calling: the web site (authenticated by the API key) says on whose behalf it acts in <c>X-User-Id</c>.
/// </summary>
public static class CallerExtensions
{
    /// <summary>
    /// Name of the header carrying the signed-in user.
    /// </summary>
    public const string HeaderName = "X-User-Id";

    /// <summary>
    /// The user on whose behalf the site calls, or <c>null</c> when there is none (or it is not a valid identifier).
    /// </summary>
    /// <param name="request">The current request.</param>
    public static Guid? GetCallerId(this HttpRequest request) =>
        Guid.TryParseExact(request.Headers[HeaderName].ToString(), "D", out var id) && id != Guid.Empty ? id : null;

    /// <summary>
    /// Turns a refused decision into its response (404 or 403).
    /// </summary>
    /// <param name="decision">The decision, not <see cref="AccessDecision.Allowed"/>.</param>
    /// <param name="controller">The controller answering.</param>
    public static IActionResult ToFailure(this AccessDecision decision, ControllerBase controller) =>
        decision == AccessDecision.NotFound ? controller.NotFound() : controller.StatusCode(StatusCodes.Status403Forbidden);
}
