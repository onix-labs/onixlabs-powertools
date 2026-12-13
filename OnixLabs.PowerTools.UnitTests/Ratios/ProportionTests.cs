using System.Globalization;
using System.Numerics;
using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Ratios;

namespace OnixLabs.PowerTools.UnitTests.Ratios;

/// <summary>
/// Verifies the arithmetic of proportions.
/// </summary>
public sealed class ProportionTests
{
    /// <summary>
    /// Verifies that each term can be found from the other three.
    /// </summary>
    /// <param name="unknown">The term to find.</param>
    /// <param name="expected">The expected value of the term.</param>
    [Theory]
    [InlineData(RatioTerm.A, "1920")]
    [InlineData(RatioTerm.B, "1080")]
    [InlineData(RatioTerm.C, "1280")]
    [InlineData(RatioTerm.D, "720")]
    public void TrySolve_ThreeKnownTerms_FindsTheFourth(RatioTerm unknown, string expected)
    {
        Dictionary<RatioTerm, BigDecimal> terms = new()
        {
            [RatioTerm.A] = 1920,
            [RatioTerm.B] = 1080,
            [RatioTerm.C] = 1280,
            [RatioTerm.D] = 720
        };

        bool isSolved = Proportion.TrySolve(unknown, terms, 10, out BigDecimal result);

        Assert.True(isSolved);
        Assert.Equal(expected, result.ToString(null, CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Verifies that a term divided by zero isn't found.
    /// </summary>
    [Fact]
    public void TrySolve_ZeroDivisor_ReturnsFalse()
    {
        Dictionary<RatioTerm, BigDecimal> terms = new() { [RatioTerm.A] = 0, [RatioTerm.B] = 9, [RatioTerm.C] = 4, [RatioTerm.D] = 0 };

        bool isSolved = Proportion.TrySolve(RatioTerm.D, terms, 10, out _);

        Assert.False(isSolved);
    }

    /// <summary>
    /// Verifies that ratios, including decimal ones, reduce to their lowest whole-number terms.
    /// </summary>
    /// <param name="left">The first term.</param>
    /// <param name="right">The second term.</param>
    /// <param name="expectedLeft">The expected first term of the reduced ratio.</param>
    /// <param name="expectedRight">The expected second term of the reduced ratio.</param>
    [Theory]
    [InlineData("1920", "1080", 16, 9)]
    [InlineData("1.5", "2", 3, 4)]
    [InlineData("0", "5", 0, 1)]
    public void TrySimplify_Ratio_ReturnsLowestTerms(string left, string right, int expectedLeft, int expectedRight)
    {
        bool isSimplified = Proportion.TrySimplify(
            BigDecimal.Parse(left, CultureInfo.InvariantCulture),
            BigDecimal.Parse(right, CultureInfo.InvariantCulture),
            out (BigInteger Left, BigInteger Right) result);

        Assert.True(isSimplified);
        Assert.Equal((new BigInteger(expectedLeft), new BigInteger(expectedRight)), result);
    }
}
