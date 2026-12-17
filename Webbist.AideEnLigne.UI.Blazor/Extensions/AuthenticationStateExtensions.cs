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

using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Webbist.AideEnLigne.UI.Blazor.Extensions;

public static class AuthenticationStateExtensions
{
    public static bool UserIsAdmin(this AuthenticationState auth) => auth.User.IsInRole("Admin");
    
    public static bool UserIsAuthor(this AuthenticationState auth, Guid authorId)
        => auth.User.FindFirst(ClaimTypes.NameIdentifier)?.Value == authorId.ToString();
}