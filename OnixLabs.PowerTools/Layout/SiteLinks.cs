namespace OnixLabs.PowerTools.Layout;

/// <summary>
/// Represents the links this site shares with the main ONIXLabs site, so the header and footer read the same on both.
/// </summary>
internal static class SiteLinks
{
    /// <summary>
    /// The address of the main ONIXLabs site.
    /// </summary>
    public const string MainSite = "https://www.onixlabs.io/";

    /// <summary>
    /// Gets the links in the header: the main site's navigation, with the tools added.
    /// </summary>
    /// <value>The links, in the order they appear.</value>
    public static IReadOnlyList<SiteLink> Navigation { get; } =
    [
        new("Home", MainSite),
        new("Products", $"{MainSite}Products/"),
        new("Consulting", $"{MainSite}Consulting"),
        new("Documentation", $"{MainSite}Documentation/"),
        new("Tools", "./", IsTools: true),
        new("About", $"{MainSite}About"),
        new("Contact", $"{MainSite}Contact")
    ];

    /// <summary>
    /// Gets the links in the footer's Products column.
    /// </summary>
    /// <value>The links, in the order they appear.</value>
    public static IReadOnlyList<SiteLink> Products { get; } =
    [
        new("Studio", $"{MainSite}Products/Studio"),
        new("Aero", $"{MainSite}Products/Aero"),
        new("ONIXPlayer", $"{MainSite}Products/ONIXPlayer"),
        new(".NET libraries", $"{MainSite}Products/DotNet"),
        new("Corda libraries", $"{MainSite}Products/Corda"),
        new("Kotlin libraries", $"{MainSite}Products/Kotlin")
    ];

    /// <summary>
    /// Gets the links in the footer's Company column.
    /// </summary>
    /// <value>The links, in the order they appear.</value>
    public static IReadOnlyList<SiteLink> Company { get; } =
    [
        new("Consulting", $"{MainSite}Consulting"),
        new("Engineering with AI", $"{MainSite}Engineering-With-AI"),
        new("Documentation", $"{MainSite}Documentation/"),
        new("About", $"{MainSite}About"),
        new("Contact", $"{MainSite}Contact"),
        new("Company Information", $"{MainSite}Legal/Company-Information")
    ];

    /// <summary>
    /// Gets the links in the footer's Legal column.
    /// </summary>
    /// <value>The links, in the order they appear.</value>
    public static IReadOnlyList<SiteLink> Legal { get; } =
    [
        new("Accessibility", $"{MainSite}Legal/Accessibility"),
        new("Cookies", $"{MainSite}Legal/Cookies"),
        new("Disclaimer", $"{MainSite}Legal/Disclaimer"),
        new("Privacy", $"{MainSite}Legal/Privacy"),
        new("Terms", $"{MainSite}Legal/Terms")
    ];

    /// <summary>
    /// Gets the links in the footer's Responsibility column, which also holds the Trust policies, as on the main site.
    /// </summary>
    /// <value>The links, in the order they appear.</value>
    public static IReadOnlyList<SiteLink> Responsibility { get; } =
    [
        new("Anti-Bribery", $"{MainSite}Legal/Anti-Bribery"),
        new("Code of Conduct", $"{MainSite}Legal/Code-Of-Conduct"),
        new("DEI Policy", $"{MainSite}Legal/Equality-Diversity-Inclusion"),
        new("Modern Slavery", $"{MainSite}Legal/Modern-Slavery"),
        new("Information Security", $"{MainSite}Legal/Information-Security"),
        new("Responsible Disclosure", $"{MainSite}Legal/Responsible-Disclosure")
    ];
}
