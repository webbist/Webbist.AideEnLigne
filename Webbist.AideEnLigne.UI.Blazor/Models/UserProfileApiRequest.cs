namespace Webbist.AideEnLigne.UI.Blazor.Models;

/// <summary>
/// Profile data refreshed at each sign-in from the identity provider and the eligibility API.
/// The role is deliberately absent: it is managed in AEL only.
/// </summary>
public class UserProfileApiRequest
{
    /// <summary>
    /// The unique identifier of the user (the identity provider's <c>sub</c> GUID).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The user's first name.
    /// </summary>
    public string Firstname { get; set; }

    /// <summary>
    /// The user's last name.
    /// </summary>
    public string Lastname { get; set; }

    /// <summary>
    /// The user's email address.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// The URL of the user's profile photo, if available.
    /// </summary>
    public string Photo { get; set; }

    /// <summary>
    /// The club to which the user is affiliated.
    /// </summary>
    public string Club { get; set; }

    /// <summary>
    /// The user's microsite URL.
    /// </summary>
    public string Microsite { get; set; }
}
