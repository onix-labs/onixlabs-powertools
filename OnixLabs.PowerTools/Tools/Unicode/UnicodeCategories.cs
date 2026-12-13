using System.Globalization;

namespace OnixLabs.PowerTools.Tools.Unicode;

/// <summary>
/// Represents the Unicode general categories: their two-letter codes and their names.
/// </summary>
internal static class UnicodeCategories
{
    /// <summary>
    /// The name of each category, by its code.
    /// </summary>
    private static readonly Dictionary<string, string> Names = new()
    {
        ["Lu"] = "Uppercase letter", ["Ll"] = "Lowercase letter", ["Lt"] = "Titlecase letter", ["Lm"] = "Modifier letter", ["Lo"] = "Other letter",
        ["Mn"] = "Non-spacing mark", ["Mc"] = "Spacing mark", ["Me"] = "Enclosing mark",
        ["Nd"] = "Decimal digit", ["Nl"] = "Letter number", ["No"] = "Other number",
        ["Pc"] = "Connector punctuation", ["Pd"] = "Dash punctuation", ["Ps"] = "Opening punctuation", ["Pe"] = "Closing punctuation",
        ["Pi"] = "Initial quotation mark", ["Pf"] = "Final quotation mark", ["Po"] = "Other punctuation",
        ["Sm"] = "Maths symbol", ["Sc"] = "Currency symbol", ["Sk"] = "Modifier symbol", ["So"] = "Other symbol",
        ["Zs"] = "Space separator", ["Zl"] = "Line separator", ["Zp"] = "Paragraph separator",
        ["Cc"] = "Control", ["Cf"] = "Format", ["Cs"] = "Surrogate", ["Co"] = "Private use", ["Cn"] = "Unassigned"
    };

    /// <summary>
    /// Names a category.
    /// </summary>
    /// <param name="code">The category's two-letter code, such as <c>Sc</c>.</param>
    /// <returns>Returns the category's name, such as <c>Currency symbol</c>, or the code itself if it isn't known.</returns>
    public static string Name(string code) => Names.GetValueOrDefault(code, code);

    /// <summary>
    /// Converts .NET's category to its two-letter code.
    /// </summary>
    /// <param name="category">The category.</param>
    /// <returns>Returns the code, such as <c>Lu</c>.</returns>
    public static string ToCode(UnicodeCategory category) => category switch
    {
        UnicodeCategory.UppercaseLetter => "Lu",
        UnicodeCategory.LowercaseLetter => "Ll",
        UnicodeCategory.TitlecaseLetter => "Lt",
        UnicodeCategory.ModifierLetter => "Lm",
        UnicodeCategory.OtherLetter => "Lo",
        UnicodeCategory.NonSpacingMark => "Mn",
        UnicodeCategory.SpacingCombiningMark => "Mc",
        UnicodeCategory.EnclosingMark => "Me",
        UnicodeCategory.DecimalDigitNumber => "Nd",
        UnicodeCategory.LetterNumber => "Nl",
        UnicodeCategory.OtherNumber => "No",
        UnicodeCategory.SpaceSeparator => "Zs",
        UnicodeCategory.LineSeparator => "Zl",
        UnicodeCategory.ParagraphSeparator => "Zp",
        UnicodeCategory.Control => "Cc",
        UnicodeCategory.Format => "Cf",
        UnicodeCategory.Surrogate => "Cs",
        UnicodeCategory.PrivateUse => "Co",
        UnicodeCategory.ConnectorPunctuation => "Pc",
        UnicodeCategory.DashPunctuation => "Pd",
        UnicodeCategory.OpenPunctuation => "Ps",
        UnicodeCategory.ClosePunctuation => "Pe",
        UnicodeCategory.InitialQuotePunctuation => "Pi",
        UnicodeCategory.FinalQuotePunctuation => "Pf",
        UnicodeCategory.OtherPunctuation => "Po",
        UnicodeCategory.MathSymbol => "Sm",
        UnicodeCategory.CurrencySymbol => "Sc",
        UnicodeCategory.ModifierSymbol => "Sk",
        UnicodeCategory.OtherSymbol => "So",
        _ => "Cn"
    };
}
