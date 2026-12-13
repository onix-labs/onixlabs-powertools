namespace OnixLabs.PowerTools.Tools.Ascii;

/// <summary>
/// Represents one character of code page 437, with its code written in each base the ASCII table shows.
/// </summary>
internal sealed record CodePage437Character
{
    /// <summary>
    /// Gets the character's code.
    /// </summary>
    /// <value>A number from 0 to 255.</value>
    public required int Code { get; init; }

    /// <summary>
    /// Gets the code in decimal.
    /// </summary>
    /// <value>Three digits, such as <c>065</c>.</value>
    public required string Decimal { get; init; }

    /// <summary>
    /// Gets the code in binary.
    /// </summary>
    /// <value>Eight digits after a <c>0b</c> prefix, such as <c>0b01000001</c>.</value>
    public required string Binary { get; init; }

    /// <summary>
    /// Gets the code in octal.
    /// </summary>
    /// <value>Three digits after a <c>0o</c> prefix, such as <c>0o101</c>.</value>
    public required string Octal { get; init; }

    /// <summary>
    /// Gets the code in hexadecimal.
    /// </summary>
    /// <value>Two digits after a <c>0x</c> prefix, such as <c>0x41</c>.</value>
    public required string Hexadecimal { get; init; }

    /// <summary>
    /// Gets the Unicode code point of the character's glyph, as a C# escape.
    /// </summary>
    /// <value>The escape, such as <c>A</c>.</value>
    public required string Unicode { get; init; }

    /// <summary>
    /// Gets what the character looks like.
    /// </summary>
    /// <value>The glyph, or a name for a character that draws nothing: <c>NULL</c> or <c>NBSP</c>.</value>
    public required string Glyph { get; init; }
}
