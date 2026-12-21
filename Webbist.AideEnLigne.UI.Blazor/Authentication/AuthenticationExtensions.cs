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

using Webbist.AideEnLigne.UI.Blazor.Configuration;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Webbist.AideEnLigne.UI.Blazor.Authentication;

/// <summary>
/// Authentification d'AEL : client OIDC de l'IdP, cookies host-only (S-40, S-41, S-43).
/// </summary>
public static class AuthenticationExtensions
{
    /// <summary>
    /// Chemin de retour de l'IdP (<c>redirect_uri</c>), neutre pour éviter la collision avec <c>/sign-in</c> (spec 4.5).
    /// </summary>
    public const string CallbackPath = "/auth/callback";

    /// <summary>
    /// Page affichée quand l'accès est refusé (non éligible, échec ou indisponibilité, S-40, S-42).
    /// </summary>
    public const string AccessDeniedPath = "/access-denied";

    /// <summary>
    /// Page de connexion.
    /// </summary>
    public const string SignInPath = "/sign-in";

    /// <summary>
    /// Schéma de cookie temporaire qui reçoit l'identité de l'IdP avant la vérification d'éligibilité :
    /// aucune identité AEL n'existe tant que le joueur n'est pas déclaré éligible.
    /// </summary>
    public const string ExternalScheme = "AelExternal";

    /// <summary>
    /// Enregistre le schéma de cookie AEL, le cookie temporaire et le client OIDC.
    /// </summary>
    /// <param name="builder">Le constructeur de l'application.</param>
    /// <returns>Le même constructeur, pour le chaînage.</returns>
    public static WebApplicationBuilder AddPlatformAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<RoleRefresher>();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddScoped<AuthenticationStateProvider, ServerAuthenticationStateProvider>();

        builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.LoginPath = SignInPath;
                options.AccessDeniedPath = AccessDeniedPath;
                ConfigureHostCookie(options.Cookie, "__Host-ael.auth");
                options.Events.OnValidatePrincipal = async context =>
                {
                    var services = context.HttpContext.RequestServices;
                    var refreshed = await services.GetRequiredService<RoleRefresher>()
                        .RefreshAsync(context.Principal, services.GetRequiredService<UserHttpClient>());
                    if (refreshed != null)
                    {
                        context.ReplacePrincipal(refreshed);
                        context.ShouldRenew = true;
                    }
                };
            })
            .AddCookie(ExternalScheme, options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
                options.SlidingExpiration = false;
                ConfigureHostCookie(options.Cookie, "__Host-ael.external");
            })
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, _ => { });

        builder.Services.AddOptions<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme)
            .Configure<IOptions<IdentityProviderOptions>, IOptions<PlatformOptions>, IWebHostEnvironment>((options, login, platform, environment) =>
            {
                var settings = login.Value;
                var callbackUrl = platform.Value.BaseUrl?.TrimEnd('/') + CallbackPath;

                options.Authority = settings.Authority;
                options.ClientId = settings.ClientId;
                options.ClientSecret = settings.ClientSecret;
                options.RequireHttpsMetadata = !environment.IsDevelopment();

                options.SignInScheme = ExternalScheme;
                options.CallbackPath = CallbackPath;

                // Code + PKCE S256, réponse en query (form_post imposerait SameSite=None, S-40).
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.ResponseMode = OpenIdConnectResponseMode.Query;
                options.UsePkce = true;

                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("email");

                // Les jetons ne servent qu'à l'ouverture de session : rien n'est conservé.
                options.SaveTokens = false;
                options.GetClaimsFromUserInfoEndpoint = false;
                options.MapInboundClaims = false;

                // state et nonce par défaut conservés ; émetteur et audience (= ClientId) vérifiés.
                options.TokenValidationParameters.ValidateIssuer = true;
                options.TokenValidationParameters.ValidateAudience = true;
                options.TokenValidationParameters.ValidateLifetime = true;

                ConfigureHostCookie(options.CorrelationCookie, "__Host-ael.correlation.");
                ConfigureHostCookie(options.NonceCookie, "__Host-ael.nonce.");

                options.Events = new OpenIdConnectEvents
                {
                    // redirect_uri fixé par la configuration : il ne dépend pas du schéma vu derrière Cloudflare et App Service (S-56).
                    OnRedirectToIdentityProvider = context =>
                    {
                        context.ProtocolMessage.RedirectUri = callbackUrl;
                        return Task.CompletedTask;
                    },
                    OnAccessDenied = context =>
                    {
                        CreateLogger(context.HttpContext).LogWarning("Connexion refusée : l'IdP a renvoyé access_denied.");
                        return RedirectToAccessDenied(context);
                    },
                    OnRemoteFailure = context =>
                    {
                        // Le message décrit l'erreur (corrélation, invalid_client, jeton invalide…) sans jeton ni code.
                        CreateLogger(context.HttpContext).LogError(context.Failure, "Connexion refusée : échec du retour de l'IdP ({ErrorType}).", context.Failure?.GetType().Name);
                        return RedirectToAccessDenied(context);
                    }
                };
            });

        return builder;
    }

    private static ILogger CreateLogger(HttpContext httpContext) =>
        httpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(AuthenticationExtensions).FullName);

    private static Task RedirectToAccessDenied(HandleRequestContext<RemoteAuthenticationOptions> context)
    {
        context.Response.Redirect(AccessDeniedPath);
        context.HandleResponse();
        return Task.CompletedTask;
    }

    private static void ConfigureHostCookie(CookieBuilder cookie, string name)
    {
        // __Host- : Secure, Path=/ et aucun Domain (S-41, S-61).
        cookie.Name = name;
        cookie.HttpOnly = true;
        cookie.SecurePolicy = CookieSecurePolicy.Always;
        cookie.SameSite = SameSiteMode.Lax;
        cookie.Path = "/";
        cookie.Domain = null;
    }
}
