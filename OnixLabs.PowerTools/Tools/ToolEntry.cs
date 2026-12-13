namespace OnixLabs.PowerTools.Tools;

/// <summary>
/// Represents one of the tools, as listed on the home page and in the tool navigation.
/// </summary>
public sealed record ToolEntry
{
    /// <summary>
    /// Gets the tool's name.
    /// </summary>
    /// <value>The name, in sentence case, such as <c>Base converter</c>.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the path the tool is served at.
    /// </summary>
    /// <value>A path relative to the site's base, such as <c>Base-Converter</c>. Never change one once published: links to it would break.</value>
    public required string Path { get; init; }

    /// <summary>
    /// Gets the name of the tool's icon.
    /// </summary>
    /// <value>The name of a Phosphor icon in the site's icon sprite, such as <c>binary</c>.</value>
    public required string Icon { get; init; }

    /// <summary>
    /// Gets the kind of work the tool does.
    /// </summary>
    /// <value>A one- or two-word category, shown as the label above the tool's title, such as <c>Encoding</c>.</value>
    public required string Category { get; init; }

    /// <summary>
    /// Gets a one-line pitch for the tool.
    /// </summary>
    /// <value>A sentence saying what the tool does.</value>
    public required string Summary { get; init; }

    /// <summary>
    /// Gets the ONIXLabs library the tool is built on.
    /// </summary>
    /// <value>The package name, such as <c>OnixLabs.Core</c>, or <see langword="null"/> for a tool that needs only .NET itself.</value>
    public string? Library { get; init; }
}
