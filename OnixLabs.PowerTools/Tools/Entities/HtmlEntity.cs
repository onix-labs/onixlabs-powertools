using System.Globalization;

namespace OnixLabs.PowerTools.Tools.Entities;

/// <summary>
/// Represents an HTML5 named character reference, such as <c>&amp;mdash;</c>.
/// </summary>
/// <param name="Name">The entity's name, without its ampersand and semicolon, such as <c>mdash</c>.</param>
/// <param name="CodePoints">The code points the entity stands for: usually one, sometimes two.</param>
internal sealed record HtmlEntity(string Name, IReadOnlyList<int> CodePoints)
{
    /// <summary>
    /// Gets the entity as it's written in HTML.
    /// </summary>
    /// <value>The name with its ampersand and semicolon, such as <c>&amp;mdash;</c>.</value>
    public string Reference => $"&{this.Name};";

    /// <summary>
    /// Gets the text the entity stands for.
    /// </summary>
    /// <value>The characters, such as <c>—</c>.</value>
    public string Text => string.Concat(this.CodePoints.Select(char.ConvertFromUtf32));

    /// <summary>
    /// Gets the code points in Unicode notation.
    /// </summary>
    /// <value>The code points, such as <c>U+2014</c>.</value>
    public string Unicode => string.Join(" ", this.CodePoints.Select(codePoint => $"U+{codePoint.ToString("X4", CultureInfo.InvariantCulture)}"));

    /// <summary>
    /// Gets the entity as numeric character references, which work everywhere a named one might not.
    /// </summary>
    /// <value>The hexadecimal references, such as <c>&amp;#x2014;</c>.</value>
    public string Numeric => string.Concat(this.CodePoints.Select(codePoint => $"&#x{codePoint.ToString("X", CultureInfo.InvariantCulture)};"));
}
