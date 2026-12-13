namespace OnixLabs.PowerTools.Layout;

/// <summary>
/// Represents a link in the site's header or footer.
/// </summary>
/// <param name="Label">The text of the link.</param>
/// <param name="Url">Where the link goes: an absolute URL on the main site, or a path in this one.</param>
/// <param name="IsTools">A value indicating whether the link is to this site, the tools, rather than the main site.</param>
public sealed record SiteLink(string Label, string Url, bool IsTools = false);
