using System.Text;

namespace OnixLabs.PowerTools.Tools.Unicode;

/// <summary>
/// Represents the Unicode lookup: the names, fetched once when they're first needed, and the description of text or a range of code points.
/// </summary>
internal static class UnicodeLookup
{
    /// <summary>
    /// The address of the names file, relative to the site.
    /// </summary>
    public const string DataPath = "data/unicode-names.txt";

    /// <summary>
    /// The highest code point.
    /// </summary>
    public const int MaximumCodePoint = 0x10FFFF;

    /// <summary>
    /// The most characters of text described at once, which keeps the page quick.
    /// </summary>
    public const int MaximumCharacters = 200;

    /// <summary>
    /// The fetching of the names, shared by every page that needs them, or <see langword="null"/> before the first.
    /// </summary>
    private static Task<UnicodeNames>? loading;

    /// <summary>
    /// Fetches the names, once, the first time they're needed; about 230 KB, compressed, so they aren't part of the site's first download.
    /// </summary>
    /// <param name="http">The client that fetches from the site.</param>
    /// <returns>Returns the names.</returns>
    public static Task<UnicodeNames> LoadAsync(HttpClient http) => loading ??= FetchAsync(http);

    /// <summary>
    /// Describes each code point of some text, in order.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="names">The names.</param>
    /// <returns>Returns the first <see cref="MaximumCharacters"/> code points, described.</returns>
    public static IReadOnlyList<UnicodeCharacter> DescribeText(string text, UnicodeNames names) =>
        [.. text.EnumerateRunes().Take(MaximumCharacters).Select(rune => Describe(rune.Value, names))];

    /// <summary>
    /// Describes a run of consecutive code points.
    /// </summary>
    /// <param name="start">The first code point.</param>
    /// <param name="count">The number of code points.</param>
    /// <param name="names">The names.</param>
    /// <returns>Returns the code points from <paramref name="start"/>, up to the last code point, described.</returns>
    public static IReadOnlyList<UnicodeCharacter> DescribeRange(int start, int count, UnicodeNames names) =>
        [.. Enumerable.Range(start, int.Min(count, MaximumCodePoint - start + 1)).Select(codePoint => Describe(codePoint, names))];

    /// <summary>
    /// Describes a code point.
    /// </summary>
    /// <param name="codePoint">The code point.</param>
    /// <param name="names">The names.</param>
    /// <returns>Returns the code point, described.</returns>
    public static UnicodeCharacter Describe(int codePoint, UnicodeNames names)
    {
        (string category, string name) = names.Describe(codePoint);
        return new UnicodeCharacter { CodePoint = codePoint, Name = name, Category = category };
    }

    /// <summary>
    /// Fetches and reads the names file, allowing a failed fetch to be tried again.
    /// </summary>
    /// <param name="http">The client that fetches from the site.</param>
    /// <returns>Returns the names.</returns>
    private static async Task<UnicodeNames> FetchAsync(HttpClient http)
    {
        try
        {
            return UnicodeNames.Parse(await http.GetStringAsync(DataPath).ConfigureAwait(false));
        }
        catch
        {
            // Why: a failed fetch, such as from a dropped connection, mustn't be remembered; the next visit to the page tries again.
            loading = null;
            throw;
        }
    }
}
