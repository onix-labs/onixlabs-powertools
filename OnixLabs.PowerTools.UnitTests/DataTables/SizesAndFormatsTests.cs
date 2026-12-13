using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Calculator;
using OnixLabs.PowerTools.Tools.Formats;
using OnixLabs.PowerTools.Tools.Sizes;

namespace OnixLabs.PowerTools.UnitTests.DataTables;

/// <summary>
/// Verifies the sizes and limits, and the format strings, tools.
/// </summary>
public sealed class SizesAndFormatsTests
{
    /// <summary>
    /// Verifies that a gibibyte converts exactly to bytes and gigabytes.
    /// </summary>
    [Fact]
    public void Convert_OneGibibyte_GivesExactBytesAndGigabytes()
    {
        Dictionary<string, string> values = SizesAndLimits.Convert(BigDecimal.One, SizesAndLimits.AllUnits.Single(unit => unit.Symbol is "GiB"))
            .ToDictionary(conversion => conversion.Unit.Symbol, conversion => conversion.Value);

        Assert.Equal("1073741824", values["B"]);
        Assert.Equal("1.073741824", values["GB"]);
        Assert.Equal("1024", values["MiB"]);
        Assert.Equal("8589934592", values["bit"]);
    }

    /// <summary>
    /// Verifies the integer limits, including the ONIXLabs 512-bit integers.
    /// </summary>
    [Fact]
    public void IntegerLimits_All_HaveTheRightSizes()
    {
        Dictionary<string, TypeLimits> limits = SizesAndLimits.IntegerLimits.ToDictionary(limit => limit.TypeName);

        Assert.Equal("2,147,483,647", limits["int (Int32)"].Maximum);
        Assert.Equal(512, limits["UInt512"].Bits);
        Assert.Equal("0", limits["UInt512"].Minimum);
        Assert.StartsWith("-", limits["Int512"].Minimum, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies the Float128 and Float256 limits, computed outside the app, against the library's own values.
    /// </summary>
    [Fact]
    public void FloatLimits_WideFloats_MatchTheLibrary()
    {
        Assert.Equal(SizesAndLimits.Float128MaximumText, NumberDisplay.FormatSignificant(new BigDecimal(Float128.MaxValue, ConversionMode.Binary), 20));
        Assert.Equal(SizesAndLimits.Float128SmallestText, NumberDisplay.FormatSignificant(new BigDecimal(Float128.Epsilon, ConversionMode.Binary), 20));
        Assert.Equal(SizesAndLimits.Float256MaximumText, NumberDisplay.FormatSignificant(new BigDecimal(Float256.MaxValue, ConversionMode.Binary), 20));
        Assert.Equal(SizesAndLimits.Float256SmallestText, NumberDisplay.FormatSignificant(new BigDecimal(Float256.Epsilon, ConversionMode.Binary), 20));
    }

    /// <summary>
    /// Verifies numeric formats, including those for whole numbers only.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <param name="format">The format.</param>
    /// <param name="expected">The expected result.</param>
    [Theory]
    [InlineData("1234.5678", "N2", "1,234.57")]
    [InlineData("42", "D8", "00000042")]
    [InlineData("255", "X8", "000000FF")]
    [InlineData("5", "B8", "00000101")]
    [InlineData("1.5", "D8", "00000001 (of the whole part, 1)")]
    [InlineData("0.1", "R", "0.1")]
    [InlineData("1234567", "#,##0,,'M'", "1M")]
    public void FormatNumber_Format_AppliesIt(string number, string format, string expected) =>
        Assert.Equal(expected, FormatStrings.FormatNumber(decimal.Parse(number, System.Globalization.CultureInfo.InvariantCulture), format));

    /// <summary>
    /// Verifies date and time formats, including U, which DateTimeOffset alone doesn't support.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="expected">The expected result for 2026-12-13 14:05:09 at UTC+1.</param>
    [Theory]
    [InlineData("yyyy-MM-dd", "2026-12-13")]
    [InlineData("HH:mm:ss", "14:05:09")]
    [InlineData("zzz", "+01:00")]
    [InlineData("u", "2026-12-13 13:05:09Z")]
    [InlineData("U", "Sunday, 13 December 2026 13:05:09")]
    public void FormatDateTime_Format_AppliesIt(string format, string expected)
    {
        DateTimeOffset moment = new(2026, 12, 13, 14, 5, 9, TimeSpan.FromHours(1));

        Assert.Equal(expected, FormatStrings.FormatDateTime(moment, format));
    }
}
