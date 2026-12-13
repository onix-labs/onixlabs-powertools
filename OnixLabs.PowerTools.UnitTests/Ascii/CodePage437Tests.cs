using OnixLabs.PowerTools.Tools.Ascii;

namespace OnixLabs.PowerTools.UnitTests.Ascii;

/// <summary>
/// Verifies the ASCII table's characters.
/// </summary>
public sealed class CodePage437Tests
{
    /// <summary>
    /// Verifies that the table holds all 256 codes, in order.
    /// </summary>
    [Fact]
    public void All_HoldsEveryCodeInOrder() => Assert.Equal(Enumerable.Range(0, 256), CodePage437.All.Select(character => character.Code));

    /// <summary>
    /// Verifies a character from each part of the code page, written in every base.
    /// </summary>
    [Fact]
    public void All_LetterA_IsWrittenInEveryBase()
    {
        CodePage437Character a = CodePage437.All[65];

        Assert.Equal(("065", "0b01000001", "0o101", "0x41", "\\u0041", "A"), (a.Decimal, a.Binary, a.Octal, a.Hexadecimal, a.Unicode, a.Glyph));
    }

    /// <summary>
    /// Verifies the glyphs DOS drew where ASCII has control codes and its upper half, and the names of the blank characters.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="glyph">The expected glyph.</param>
    [Theory]
    [InlineData(0, "NULL")]
    [InlineData(1, "☺")]
    [InlineData(201, "╔")]
    [InlineData(227, "π")]
    [InlineData(255, "NBSP")]
    public void All_Code_HasTheDosGlyph(int code, string glyph) => Assert.Equal(glyph, CodePage437.All[code].Glyph);
}
