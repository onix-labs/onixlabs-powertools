namespace OnixLabs.PowerTools.Tools.Tokens;

/// <summary>
/// Represents a set of characters a token can be drawn from.
/// </summary>
internal sealed record TokenCharacterSet
{
    /// <summary>
    /// Gets the identifier the set is selected by.
    /// </summary>
    /// <value>A stable, kebab-case identifier, such as <c>digits</c>.</value>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the name of the set.
    /// </summary>
    /// <value>The name on its toggle, such as <c>Digits</c>.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the characters in the set.
    /// </summary>
    /// <value>The characters, shown as the toggle's tooltip so it's clear exactly what's included.</value>
    public required string Characters { get; init; }

    /// <summary>
    /// Gets the character sets the token generator offers: the old site's five, which are the <c>SecurityTokenBuilder</c>'s own sets.
    /// </summary>
    /// <value>Uppercase and lowercase letters, digits, and the basic and extended special characters, which include the basic ones.</value>
    public static IReadOnlyList<TokenCharacterSet> All { get; } =
    [
        new() { Id = "upper", Name = "Uppercase", Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ" },
        new() { Id = "lower", Name = "Lowercase", Characters = "abcdefghijklmnopqrstuvwxyz" },
        new() { Id = "digits", Name = "Digits", Characters = "0123456789" },
        new() { Id = "basic", Name = "Special (basic)", Characters = "!@#$%^&*" },
        new() { Id = "extended", Name = "Special (extended)", Characters = "!@#$%^&*()_+-={}[]:;\"'<>,.?/~`|\\" }
    ];
}
