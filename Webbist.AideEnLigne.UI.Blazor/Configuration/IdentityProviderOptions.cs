using System.ComponentModel.DataAnnotations;

namespace Webbist.AideEnLigne.UI.Blazor.Configuration;

/// <summary>
/// Configuration du client OIDC d'AEL face à l'IdP (section <c>IdentityProvider</c>).
/// </summary>
public sealed class IdentityProviderOptions
{
    /// <summary>
    /// Nom de la section de configuration.
    /// </summary>
    public const string SectionName = "IdentityProvider";

    /// <summary>
    /// URL de l'IdP (l'émetteur, sans barre finale).
    /// </summary>
    [Required]
    public string Authority { get; set; }

    /// <summary>
    /// Identifiant du client OIDC de la plateforme (par exemple <c>aide-en-ligne-tennis</c>).
    /// </summary>
    [Required]
    public string ClientId { get; set; }

    /// <summary>
    /// Secret du client confidentiel. Jamais dans le dépôt : <c>dotnet user-secrets</c>, App Service ou Key Vault (S-63).
    /// </summary>
    [Required]
    public string ClientSecret { get; set; }
}
