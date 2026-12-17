namespace Webbist.AideEnLigne.UI.Blazor.Configuration;

/// <summary>
/// Enregistrement et validation au démarrage de la configuration propre à la plateforme (C12, S-63).
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    /// Lie les sections <c>Platform</c>, <c>IdentityProvider</c> et <c>ProductApi</c> ; le démarrage est refusé
    /// si une valeur est absente ou n'est pas une URL HTTPS absolue (HTTP toléré en développement seulement).
    /// </summary>
    /// <param name="builder">Le constructeur de l'application.</param>
    /// <returns>Le même constructeur, pour le chaînage.</returns>
    public static WebApplicationBuilder AddPlatformConfiguration(this WebApplicationBuilder builder)
    {
        var allowHttp = builder.Environment.IsDevelopment();

        builder.Services.AddOptions<PlatformOptions>()
            .BindConfiguration(PlatformOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(o => IsValidUrl(o.BaseUrl, allowHttp), "Platform:BaseUrl doit être une URL HTTPS absolue.")
            .Validate(o => IsValidUrl(o.MainSiteUrl, allowHttp), "Platform:MainSiteUrl doit être une URL HTTPS absolue.")
            .Validate(o => string.IsNullOrWhiteSpace(o.EmailLogoUrl) || IsValidUrl(o.EmailLogoUrl, allowHttp),
                "Platform:EmailLogoUrl doit être une URL HTTPS absolue.")
            .ValidateOnStart();

        builder.Services.AddOptions<IdentityProviderOptions>()
            .BindConfiguration(IdentityProviderOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(o => IsValidUrl(o.Authority, allowHttp), "IdentityProvider:Authority doit être une URL HTTPS absolue.")
            .ValidateOnStart();

        builder.Services.AddOptions<ProductApiOptions>()
            .BindConfiguration(ProductApiOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(o => IsValidUrl(o.EligibilityApiUrl, allowHttp), "ProductApi:EligibilityApiUrl doit être une URL HTTPS absolue.")
            .ValidateOnStart();

        return builder;
    }

    private static bool IsValidUrl(string value, bool allowHttp)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            return false;

        return uri.Scheme == Uri.UriSchemeHttps || (allowHttp && uri.Scheme == Uri.UriSchemeHttp);
    }
}
