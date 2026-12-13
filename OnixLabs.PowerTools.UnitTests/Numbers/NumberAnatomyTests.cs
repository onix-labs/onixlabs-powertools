using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Numbers;

namespace OnixLabs.PowerTools.UnitTests.Numbers;

/// <summary>
/// Verifies the number inspector's dissection of numbers.
/// </summary>
public sealed class NumberAnatomyTests
{
    /// <summary>
    /// Verifies that a number is split into the parts NumberInfo describes, keeping its trailing zeros in the unscaled value.
    /// </summary>
    [Fact]
    public void GetParts_Number_SplitsItIntoItsParts()
    {
        Assert.True(NumberAnatomy.TryParse("-123.4500", out NumberInfo number));

        Dictionary<string, string> parts = NumberAnatomy.GetParts(number).ToDictionary(part => part.Name, part => part.Value);

        Assert.Equal("−1 (negative)", parts["Sign"]);
        Assert.Equal("-1234500", parts["Unscaled value"]);
        Assert.Equal("4", parts["Scale"]);
        Assert.Equal("-12345", parts["Significand"]);
        Assert.Equal("-2", parts["Exponent"]);
        Assert.Equal("7", parts["Precision"]);
    }

    /// <summary>
    /// Verifies that 0.1 is exact in decimal and shown to every digit in double, where it can't be held exactly.
    /// </summary>
    [Fact]
    public void GetStoredValues_PointOne_ShowsWhatEachTypeHolds()
    {
        Assert.True(NumberAnatomy.TryParse("0.1", out NumberInfo number));

        Dictionary<string, StoredValue> stored = NumberAnatomy.GetStoredValues("0.1", number).ToDictionary(value => value.TypeName);

        Assert.True(stored["decimal"].IsExact);
        Assert.False(stored["double"].IsExact);
        Assert.Equal("0.1000000000000000055511151231257827021181583404541015625", stored["double"].Value);
        Assert.Equal("5.55112E-18", stored["double"].Error);
    }

    /// <summary>
    /// Verifies that a number too large for a type is reported as out of its range, rather than as infinity.
    /// </summary>
    [Fact]
    public void GetStoredValues_HugeNumber_ReportsOutOfRange()
    {
        Assert.True(NumberAnatomy.TryParse("1e400", out NumberInfo number));

        Dictionary<string, StoredValue> stored = NumberAnatomy.GetStoredValues("1e400", number).ToDictionary(value => value.TypeName);

        Assert.False(stored["double"].IsInRange);
        Assert.False(stored["decimal"].IsInRange);
        Assert.True(stored["Float256"].IsInRange);
    }

    /// <summary>
    /// Verifies that text that isn't a number is refused.
    /// </summary>
    /// <param name="text">The text.</param>
    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1.2.3")]
    public void TryParse_NotANumber_ReturnsFalse(string text) => Assert.False(NumberAnatomy.TryParse(text, out _));
}
