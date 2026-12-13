using System.Globalization;

namespace OnixLabs.PowerTools.Tools.Unicode;

/// <summary>
/// Represents the names and general categories of Unicode code points, read from the file scripts/generate_unicode_names.py writes.
/// </summary>
internal sealed class UnicodeNames
{
    /// <summary>
    /// The first Hangul syllable, U+AC00.
    /// </summary>
    private const int HangulBase = 0xAC00;

    /// <summary>
    /// The number of Hangul syllables that share a leading consonant: 21 vowels × 28 trailing consonants.
    /// </summary>
    private const int HangulLeadCount = 21 * 28;

    /// <summary>
    /// The prefix of a Hangul syllable's name, which the rule completes from its parts.
    /// </summary>
    private const string HangulPrefix = "HANGUL SYLLABLE ";

    /// <summary>
    /// The short names of the 19 leading consonants, in order, as the Unicode Standard's Hangul syllable naming rule uses them.
    /// </summary>
    private static readonly string[] HangulLeads = ["G", "GG", "N", "D", "DD", "R", "M", "B", "BB", "S", "SS", "", "J", "JJ", "C", "K", "T", "P", "H"];

    /// <summary>
    /// The short names of the 21 vowels, in order.
    /// </summary>
    private static readonly string[] HangulVowels =
        ["A", "AE", "YA", "YAE", "EO", "E", "YEO", "YE", "O", "WA", "WAE", "OE", "YO", "U", "WEO", "WE", "WI", "YU", "EU", "YI", "I"];

    /// <summary>
    /// The short names of the 27 trailing consonants, after the empty one for a syllable without, in order.
    /// </summary>
    private static readonly string[] HangulTails =
        ["", "G", "GG", "GS", "N", "NJ", "NH", "D", "L", "LG", "LM", "LB", "LS", "LT", "LP", "LH", "M", "B", "BS", "S", "SS", "NG", "J", "C", "K", "T", "P", "H"];

    /// <summary>
    /// The listed names and categories, by code point.
    /// </summary>
    private readonly Dictionary<int, (string Category, string Name)> listed = [];

    /// <summary>
    /// The ranges whose names follow a rule: a prefix and the code point in hexadecimal, or for Hangul, the syllable's parts.
    /// </summary>
    private readonly List<(int Start, int End, string Category, string Prefix)> ranges = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="UnicodeNames"/> class.
    /// </summary>
    /// <param name="data">
    /// The file's text: a line per code point, <c>HEX;CATEGORY;NAME</c>; a line per rule-named range, <c>@START-END;CATEGORY;PREFIX</c>; and
    /// comments starting with <c>#</c>.
    /// </param>
    public UnicodeNames(string data)
    {
        foreach (string line in data.Split('\n'))
        {
            string[] fields = line.TrimEnd('\r').Split(';', 3);

            if (fields.Length is not 3 || line.StartsWith('#'))
                continue;

            if (line.StartsWith('@'))
            {
                string[] bounds = fields[0][1..].Split('-');
                this.ranges.Add((ParseHex(bounds[0]), ParseHex(bounds[1]), fields[1], fields[2]));
            }
            else
            {
                this.listed[ParseHex(fields[0])] = (fields[1], fields[2]);
            }
        }
    }

    /// <summary>
    /// Gets the Unicode version the names are from.
    /// </summary>
    /// <value>The version, such as <c>17.0.0</c>, or <see langword="null"/> if the file doesn't say.</value>
    public string? Version { get; private init; }

    /// <summary>
    /// Reads the file, including the Unicode version from its first comment.
    /// </summary>
    /// <param name="data">The file's text.</param>
    /// <returns>Returns the names.</returns>
    public static UnicodeNames Parse(string data)
    {
        string firstLine = data.Split('\n', 2)[0];
        string[] words = firstLine.Split(' ');
        int unicode = Array.IndexOf(words, "Unicode");

        return new UnicodeNames(data) { Version = firstLine.StartsWith('#') && unicode >= 0 && unicode + 1 < words.Length ? words[unicode + 1] : null };
    }

    /// <summary>
    /// Finds the name and general category of a code point.
    /// </summary>
    /// <param name="codePoint">The code point.</param>
    /// <returns>Returns the two-letter general category, such as <c>Lu</c>, and the name, or a label in angle brackets for a code point without one.</returns>
    public (string Category, string Name) Describe(int codePoint)
    {
        if (this.listed.TryGetValue(codePoint, out (string Category, string Name) entry))
            return entry;

        foreach ((int start, int end, string category, string prefix) in this.ranges)
        {
            if (codePoint < start || codePoint > end)
                continue;

            return prefix == HangulPrefix ? (category, NameHangulSyllable(codePoint)) : (category, prefix + codePoint.ToString("X4", CultureInfo.InvariantCulture));
        }

        string fallback = UnicodeCategories.ToCode(CharUnicodeInfo.GetUnicodeCategory(codePoint));

        return fallback switch
        {
            "Cc" => (fallback, "<control>"),
            "Co" => (fallback, "<private use>"),
            "Cs" => (fallback, "<surrogate>"),
            _ => ("Cn", "<unassigned>")
        };
    }

    /// <summary>
    /// Names a Hangul syllable from its leading consonant, vowel and trailing consonant, as the Unicode Standard (section 3.12) specifies.
    /// </summary>
    /// <param name="codePoint">The syllable's code point, from U+AC00 to U+D7A3.</param>
    /// <returns>Returns the syllable's name, such as <c>HANGUL SYLLABLE HAN</c>.</returns>
    private static string NameHangulSyllable(int codePoint)
    {
        int index = codePoint - HangulBase;
        return HangulPrefix + HangulLeads[index / HangulLeadCount] + HangulVowels[index % HangulLeadCount / 28] + HangulTails[index % 28];
    }

    /// <summary>
    /// Reads a hexadecimal number.
    /// </summary>
    /// <param name="hex">The digits.</param>
    /// <returns>Returns the number.</returns>
    private static int ParseHex(string hex) => int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
}
