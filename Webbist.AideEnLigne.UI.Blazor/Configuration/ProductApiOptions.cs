using System.ComponentModel.DataAnnotations;

namespace Webbist.AideEnLigne.UI.Blazor.Configuration;

/// <summary>
/// Configuration de l'API d'éligibilité du produit (TEL, PEL, PPEL, section <c>ProductApi</c>).
/// </summary>
public sealed class ProductApiOptions
{
    /// <summary>
    /// Nom de la section de configuration.
    /// </summary>
    public const string SectionName = "ProductApi";

    /// <summary>
    /// URL du service d'éligibilité, sans l'identifiant du joueur.
    /// </summary>
    [Required]
    public string EligibilityApiUrl { get; set; }

    /// <summary>
    /// Clé d'API envoyée dans l'en-tête <c>X-Api-Key</c>. Jamais dans le dépôt (S-63).
    /// </summary>
    [Required]
    public string EligibilityApiKey { get; set; }
}
