using System.Globalization;
using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Calculator;

namespace OnixLabs.PowerTools.UnitTests.Calculator;

/// <summary>
/// Verifies the formatting of results to a number of significant digits.
/// </summary>
public sealed class NumberDisplayTests
{
    /// <summary>
    /// Verifies that values are rounded half away from zero, and written in full or in scientific notation by size.
    /// </summary>
    /// <param name="value">The value to format.</param>
    /// <param name="digits">The number of significant digits.</param>
    /// <param name="expected">The expected text.</param>
    [Theory]
    [InlineData("0", 5, "0")]
    [InlineData("123.456", 5, "123.46")]
    [InlineData("-123.456", 5, "-123.46")]
    [InlineData("9.9999", 3, "10")]
    [InlineData("1500", 10, "1500")]
    [InlineData("0.00042", 10, "0.00042")]
    [InlineData("602214076000000000000000000000000", 10, "6.02214076E+32")]
    [InlineData("0.000000000001234", 10, "1.234E-12")]
    public void FormatSignificant_Value_ReturnsRoundedText(string value, int digits, string expected)
    {
        BigDecimal number = BigDecimal.Parse(value, CultureInfo.InvariantCulture);

        string text = NumberDisplay.FormatSignificant(number, digits);

        Assert.Equal(expected, text);
    }
}
