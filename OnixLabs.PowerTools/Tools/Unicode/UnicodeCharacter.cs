using System.Globalization;

namespace OnixLabs.PowerTools.Tools.Unicode;

/// <summary>
/// Represents one Unicode code point, described: its name and category, its encodings, and how to write it in code.
/// </summary>
public sealed record UnicodeCharacter
{
    /// <summary>
    /// Gets the code point.
    /// </summary>
    /// <value>A number from 0 to 0x10FFFF.</value>
    public required int CodePoint { get; init; }

    /// <summary>
    /// Gets the code point's name.
    /// </summary>
    /// <value>The Unicode name, such as <c>EURO SIGN</c>, or a label in angle brackets for a code point without one.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the code point's general category.
    /// </summary>
    /// <value>The two-letter code, such as <c>Sc</c>.</value>
    public required string Category { get; init; }

    /// <summary>
    /// Gets the code point in Unicode notation.
    /// </summary>
    /// <value>The code point, such as <c>U+20AC</c>.</value>
    public string Notation => $"U+{this.CodePoint.ToString("X4", CultureInfo.InvariantCulture)}";

    /// <summary>
    /// Gets the character as text, or nothing for a surrogate, which can't stand alone.
    /// </summary>
    /// <value>The character.</value>
    public string Text => this.CodePoint is >= 0xD800 and <= 0xDFFF ? string.Empty : char.ConvertFromUtf32(this.CodePoint);

    /// <summary>
    /// Gets what to show for the character: the character itself, a dotted circle under a combining mark, or nothing for an invisible one.
    /// </summary>
    /// <value>The glyph to show, or an empty string for a control, format or separator character, which draws nothing.</value>
    public string Glyph => this.Category switch
    {
        "Mn" or "Me" or "Mc" => $"◌{this.Text}",
        "Cc" or "Cf" or "Cs" or "Cn" or "Zl" or "Zp" => string.Empty,
        _ => this.Text
    };

    /// <summary>
    /// Gets the category's name.
    /// </summary>
    /// <value>The name, such as <c>Currency symbol</c>.</value>
    public string CategoryName => UnicodeCategories.Name(this.Category);

    /// <summary>
    /// Gets the character's UTF-8 bytes.
    /// </summary>
    /// <value>The bytes in hexadecimal, separated by spaces, such as <c>E2 82 AC</c>.</value>
    public string Utf8 => this.Text.Length is 0 ? "—" : Convert.ToHexString(System.Text.Encoding.UTF8.GetBytes(this.Text)).Chunk(2).Select(pair => new string(pair)).Aggregate((a, b) => $"{a} {b}");

    /// <summary>
    /// Gets the character's UTF-16 code units.
    /// </summary>
    /// <value>The code units in hexadecimal, separated by spaces: two, a surrogate pair, above U+FFFF.</value>
    public string Utf16 => this.Text.Length is 0
        ? this.CodePoint.ToString("X4", CultureInfo.InvariantCulture)
        : string.Join(" ", this.Text.Select(unit => ((int)unit).ToString("X4", CultureInfo.InvariantCulture)));

    /// <summary>
    /// Gets the character as a C# escape.
    /// </summary>
    /// <value>The escape, such as <c>€</c>, or <c>\U0001F44B</c> above U+FFFF.</value>
    public string CSharpEscape => this.CodePoint > 0xFFFF
        ? $"\\U{this.CodePoint.ToString("X8", CultureInfo.InvariantCulture)}"
        : $"\\u{this.CodePoint.ToString("X4", CultureInfo.InvariantCulture)}";

    /// <summary>
    /// Gets the character as a JavaScript escape.
    /// </summary>
    /// <value>The escape, such as <c>€</c>, or <c>\u{1F44B}</c> above U+FFFF.</value>
    public string JavaScriptEscape => this.CodePoint > 0xFFFF
        ? $"\\u{{{this.CodePoint.ToString("X", CultureInfo.InvariantCulture)}}}"
        : $"\\u{this.CodePoint.ToString("X4", CultureInfo.InvariantCulture)}";

    /// <summary>
    /// Gets the character as an HTML numeric character reference.
    /// </summary>
    /// <value>The reference, such as <c>&amp;#x20AC;</c>.</value>
    public string HtmlReference => $"&#x{this.CodePoint.ToString("X", CultureInfo.InvariantCulture)};";

    /// <summary>
    /// Gets the character percent-encoded, as in a URL.
    /// </summary>
    /// <value>The UTF-8 bytes percent-encoded, such as <c>%E2%82%AC</c>, or the character itself if a URL needs no encoding for it.</value>
    public string UrlEncoded => this.Text.Length is 0 ? "—" : Uri.EscapeDataString(this.Text);
}
