using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace Webbist.AideEnLigne.UI.Blazor.Hosting;

/// <summary>
/// Durcissement du pipeline d'AEL derrière Cloudflare et Azure App Service : proxys connus (S-56),
/// HTTPS et HSTS (S-01), cookie anti-CSRF host-only (S-41).
/// </summary>
public static class HostingExtensions
{
    /// <summary>
    /// Nom du cookie anti-CSRF de Blazor (préfixe <c>__Host-</c>, S-41).
    /// </summary>
    public const string AntiforgeryCookieName = "__Host-ael.antiforgery";

    /// <summary>
    /// Enregistre <c>ForwardedHeaders</c> (limité aux réseaux de <c>Hosting:ForwardedHeaders:KnownNetworks</c>), HSTS
    /// et le cookie anti-CSRF.
    /// </summary>
    /// <param name="builder">Le constructeur de l'application.</param>
    /// <returns>Le même constructeur, pour le chaînage.</returns>
    public static WebApplicationBuilder AddHostingHardening(this WebApplicationBuilder builder)
    {
        var knownNetworks = builder.Configuration.GetSection("Hosting:ForwardedHeaders:KnownNetworks").Get<string[]>() ?? [];
        var baseUrl = builder.Configuration["Platform:BaseUrl"];

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                                       ForwardedHeaders.XForwardedProto |
                                       ForwardedHeaders.XForwardedHost;

            // Sans limite : la chaîne X-Forwarded-For est lue de droite à gauche tant que les adresses
            // sont des proxys connus ; la première adresse inconnue est l'IP réelle du client (S-56).
            options.ForwardLimit = null;

            foreach (var network in knownNetworks)
                options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));

            // X-Forwarded-Host n'est accepté que pour l'hôte public de cette instance.
            if (Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
                options.AllowedHosts.Add(baseUri.Host);
        });

        builder.Services.AddHsts(options =>
        {
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(365);
        });

        builder.Services.AddAntiforgery(options =>
        {
            options.Cookie.Name = AntiforgeryCookieName;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        return builder;
    }

    /// <summary>
    /// Ajoute au pipeline <c>ForwardedHeaders</c>, la gestion d'erreurs, HSTS et la redirection HTTPS, dans l'ordre requis.
    /// </summary>
    /// <param name="app">L'application Web à configurer.</param>
    /// <returns>La même application, pour le chaînage.</returns>
    public static WebApplication UseHostingHardening(this WebApplication app)
    {
        // En premier : le schéma et l'hôte publics doivent être connus avant tout le reste (redirect_uri OIDC).
        app.UseForwardedHeaders();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        return app;
    }
}
