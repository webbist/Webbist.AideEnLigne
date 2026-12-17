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
    /// Format accepté pour les couleurs configurables.
    /// </summary>
    public const string ColorPattern = "^#[0-9a-fA-F]{6}$";

    private const string DefaultAccentColor = "#466594";
    private const string DefaultHeaderColor = "#5c935a";

    /// <summary>
    /// Couleur d'accent effective (valeur par défaut si la configuration est vide).
    /// </summary>
    public string EffectiveAccentColor => string.IsNullOrWhiteSpace(AccentColor) ? DefaultAccentColor : AccentColor;

    /// <summary>
    /// Couleur d'en-tête effective (valeur par défaut si la configuration est vide).
    /// </summary>
    public string EffectiveHeaderColor => string.IsNullOrWhiteSpace(HeaderColor) ? DefaultHeaderColor : HeaderColor;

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
    /// Couleur d'accent (boutons, liens, éléments actifs) au format <c>#RRGGBB</c>, reprise du produit hôte
    /// (<c>DesignDefaultAccentColor</c>).
    /// </summary>
    [RegularExpression(ColorPattern)]
    public string AccentColor { get; set; } = DefaultAccentColor;

    /// <summary>
    /// Couleur de l'en-tête au format <c>#RRGGBB</c>, reprise du produit hôte (<c>DesignDefaultHeaderColor</c>).
    /// </summary>
    [RegularExpression(ColorPattern)]
    public string HeaderColor { get; set; } = DefaultHeaderColor;

    /// <summary>
    /// Adresse de l'expéditeur des courriels de notification.
    /// </summary>
    public string EmailFrom { get; set; }

    /// <summary>
    /// URL absolue du logo affiché en tête des courriels (optionnelle).
    /// </summary>
    public string EmailLogoUrl { get; set; }
}
