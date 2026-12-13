using OnixLabs.PowerTools.Tools.Colours;

namespace OnixLabs.PowerTools.UnitTests.Colours;

/// <summary>
/// Verifies the colour picker's conversions between hex, RGB and HSL.
/// </summary>
public sealed class ColourTests
{
    /// <summary>
    /// Verifies RGB to HSL, including the colours the old site's conversion got wrong.
    /// </summary>
    /// <param name="hex">The colour in hex.</param>
    /// <param name="hue">The expected hue.</param>
    /// <param name="saturation">The expected saturation.</param>
    /// <param name="lightness">The expected lightness.</param>
    [Theory]
    [InlineData("#000000", 0, 0, 0)]
    [InlineData("#FFFFFF", 0, 0, 100)]
    [InlineData("#808080", 0, 0, 50)]
    [InlineData("#FF0000", 0, 100, 50)]
    [InlineData("#00FF00", 120, 100, 50)]
    [InlineData("#0000FF", 240, 100, 50)]
    [InlineData("#F79533", 30, 92, 58)]
    [InlineData("#1098AD", 188, 83, 37)]
    [InlineData("#FF00EE", 304, 100, 50)]
    public void ToHsl_Colour_ReturnsHueSaturationAndLightness(string hex, int hue, int saturation, int lightness)
    {
        Assert.True(Colour.TryParseHex(hex, out Colour colour));

        HslColour hsl = colour.ToHsl();

        Assert.Equal(new HslColour(hue, saturation, lightness), hsl);
    }

    /// <summary>
    /// Verifies HSL to RGB.
    /// </summary>
    /// <param name="hue">The hue.</param>
    /// <param name="saturation">The saturation.</param>
    /// <param name="lightness">The lightness.</param>
    /// <param name="expected">The expected colour in hex.</param>
    [Theory]
    [InlineData(0, 100, 50, "#FF0000")]
    [InlineData(120, 100, 50, "#00FF00")]
    [InlineData(240, 100, 50, "#0000FF")]
    [InlineData(300, 100, 25, "#800080")]
    [InlineData(0, 0, 50, "#808080")]
    [InlineData(359, 100, 50, "#FF0004")]
    public void FromHsl_HueSaturationAndLightness_ReturnsColour(int hue, int saturation, int lightness, string expected)
    {
        Colour colour = Colour.FromHsl(new HslColour(hue, saturation, lightness));

        Assert.Equal(expected, colour.Hex);
    }

    /// <summary>
    /// Verifies that only six-digit hex codes are read, with or without the hash.
    /// </summary>
    /// <param name="text">The text to read.</param>
    /// <param name="isColour">Whether the text is a colour.</param>
    [Theory]
    [InlineData("#f79533", true)]
    [InlineData("F79533", true)]
    [InlineData("#F795", false)]
    [InlineData("#GGGGGG", false)]
    [InlineData("", false)]
    public void TryParseHex_Text_AcceptsOnlySixDigits(string text, bool isColour) => Assert.Equal(isColour, Colour.TryParseHex(text, out _));

    /// <summary>
    /// Verifies which colours take black text on the swatch and which take white.
    /// </summary>
    /// <param name="hex">The colour in hex.</param>
    /// <param name="isLight">Whether black text reads better on it.</param>
    [Theory]
    [InlineData("#FFFFFF", true)]
    [InlineData("#F79533", true)]
    [InlineData("#000000", false)]
    [InlineData("#5073B8", false)]
    public void IsLight_Colour_PicksTheTextThatReadsBetter(string hex, bool isLight)
    {
        Assert.True(Colour.TryParseHex(hex, out Colour colour));

        Assert.Equal(isLight, colour.IsLight);
    }
}
