using System.ComponentModel.DataAnnotations;

namespace Webbist.AideEnLigne.UI.Blazor.Configuration;

/// <summary>
/// Configuration de la plateforme servie par cette instance (section <c>Platform</c>, spec C12).
/// Aucun nom de sport, de club ou de domaine n'est connu du code : tout vient d'ici.
/// </summary>
public sealed class PlatformOptions
{
    /// <summary>
    /// Nom de la section de configuration.
    /// </summary>
    public const string SectionName = "Platform";

    /// <summary>
    /// Clé technique de la plateforme (par exemple <c>tel</c>).
    /// </summary>
    [Required]
    public string Key { get; set; }

    /// <summary>
    /// Nom affiché de la plateforme, utilisé dans les textes localisés (<c>{PlatformName}</c>).
    /// </summary>
    [Required]
    public string Name { get; set; }

    /// <summary>
    /// URL publique de cette instance d'AEL (HTTPS, sans barre finale).
    /// </summary>
    [Required]
    public string BaseUrl { get; set; }

    /// <summary>
    /// Lien vers le site principal de la plateforme (page d'accès refusé).
    /// </summary>
    [Required]
    public string MainSiteUrl { get; set; }

    /// <summary>
    /// Adresse de l'expéditeur des courriels de notification.
    /// </summary>
    public string EmailFrom { get; set; }

    /// <summary>
    /// URL absolue du logo affiché en tête des courriels (optionnelle).
    /// </summary>
    public string EmailLogoUrl { get; set; }
}
