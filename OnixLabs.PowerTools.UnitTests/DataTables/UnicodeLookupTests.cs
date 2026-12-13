using OnixLabs.PowerTools.Tools.Unicode;

namespace OnixLabs.PowerTools.UnitTests.DataTables;

/// <summary>
/// Verifies the Unicode lookup against the generated names file in the repository.
/// </summary>
public sealed class UnicodeLookupTests
{
    /// <summary>
    /// The names, read from the repository's generated file.
    /// </summary>
    private static readonly UnicodeNames Names = UnicodeNames.Parse(File.ReadAllText(FindDataFile()));

    /// <summary>
    /// Verifies names that are listed, made by a rule, made by the Hangul rule, or absent.
    /// </summary>
    /// <param name="codePoint">The code point.</param>
    /// <param name="category">The expected category.</param>
    /// <param name="name">The expected name.</param>
    [Theory]
    [InlineData(0x41, "Lu", "LATIN CAPITAL LETTER A")]
    [InlineData(0x20AC, "Sc", "EURO SIGN")]
    [InlineData(0x1F44B, "So", "WAVING HAND SIGN")]
    [InlineData(0x4E2D, "Lo", "CJK UNIFIED IDEOGRAPH-4E2D")]
    [InlineData(0xD55C, "Lo", "HANGUL SYLLABLE HAN")]
    [InlineData(0xAC00, "Lo", "HANGUL SYLLABLE GA")]
    [InlineData(0x0000, "Cc", "<control>")]
    [InlineData(0xE000, "Co", "<private use>")]
    public void Describe_CodePoint_ReturnsItsNameAndCategory(int codePoint, string category, string name)
    {
        (string actualCategory, string actualName) = Names.Describe(codePoint);

        Assert.Equal((category, name), (actualCategory, actualName));
    }

    /// <summary>
    /// Verifies that the file names the Unicode version it's from.
    /// </summary>
    [Fact]
    public void Parse_File_ReadsTheUnicodeVersion() => Assert.Matches(@"^\d+\.\d+\.\d+$", Names.Version ?? string.Empty);

    /// <summary>
    /// Verifies the encodings and escapes of a character above U+FFFF, which needs a surrogate pair in UTF-16.
    /// </summary>
    [Fact]
    public void Describe_Emoji_GivesEveryEncodingAndEscape()
    {
        UnicodeCharacter wave = UnicodeLookup.Describe(0x1F44B, Names);

        Assert.Equal("U+1F44B", wave.Notation);
        Assert.Equal("F0 9F 91 8B", wave.Utf8);
        Assert.Equal("D83D DC4B", wave.Utf16);
        Assert.Equal("\\U0001F44B", wave.CSharpEscape);
        Assert.Equal("\\u{1F44B}", wave.JavaScriptEscape);
        Assert.Equal("&#x1F44B;", wave.HtmlReference);
        Assert.Equal("%F0%9F%91%8B", wave.UrlEncoded);
    }

    /// <summary>
    /// Verifies that text is described a code point at a time, so an emoji is one entry, not two UTF-16 units.
    /// </summary>
    [Fact]
    public void DescribeText_TextWithEmoji_DescribesEachCodePoint()
    {
        IReadOnlyList<UnicodeCharacter> characters = UnicodeLookup.DescribeText("€👋", Names);

        Assert.Equal(["EURO SIGN", "WAVING HAND SIGN"], characters.Select(character => character.Name));
    }

    /// <summary>
    /// Finds the names file, walking up from the tests to the repository.
    /// </summary>
    /// <returns>Returns the file's path.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the file can't be found.</exception>
    private static string FindDataFile()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            string candidate = Path.Combine(directory.FullName, "OnixLabs.PowerTools", "wwwroot", "data", "unicode-names.txt");

            if (File.Exists(candidate))
                return candidate;
        }

        throw new FileNotFoundException("The generated unicode-names.txt couldn't be found above the test assembly.");
    }
}
