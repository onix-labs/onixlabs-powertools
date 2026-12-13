using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Ratios;

namespace OnixLabs.PowerTools.UnitTests.Ratios;

/// <summary>
/// Verifies that the ratio calculator recalculates the term the old onixlabs.io calculator did.
/// </summary>
public sealed class RecalculateTests
{
    /// <summary>
    /// Verifies which term each change recalculates, with and without locks, starting from 16 : 9 = 32 : 18 with one term then changed.
    /// </summary>
    /// <param name="changed">The term that changed.</param>
    /// <param name="locks">The locked pairs.</param>
    /// <param name="expectedTerm">The term expected to be recalculated.</param>
    /// <param name="expectedValue">Its expected new value.</param>
    [Theory]
    [InlineData(RatioTerm.A, RatioLocks.None, RatioTerm.B, "10.125")]
    [InlineData(RatioTerm.B, RatioLocks.None, RatioTerm.A, "17.7777777778")]
    [InlineData(RatioTerm.C, RatioLocks.None, RatioTerm.D, "20.25")]
    [InlineData(RatioTerm.D, RatioLocks.None, RatioTerm.C, "35.5555555556")]
    [InlineData(RatioTerm.A, RatioLocks.Antecedents, RatioTerm.C, "36")]
    [InlineData(RatioTerm.C, RatioLocks.Antecedents, RatioTerm.A, "18")]
    [InlineData(RatioTerm.B, RatioLocks.Consequents, RatioTerm.D, "20")]
    [InlineData(RatioTerm.D, RatioLocks.Consequents, RatioTerm.B, "10")]
    public void Recalculate_ChangedTerm_RecalculatesItsPartner(RatioTerm changed, RatioLocks locks, RatioTerm expectedTerm, string expectedValue)
    {
        // Each case changes one term of 16 : 9 = 32 : 18 to 18, 10, 36 or 20 respectively.
        Dictionary<RatioTerm, BigDecimal> terms = new() { [RatioTerm.A] = 16, [RatioTerm.B] = 9, [RatioTerm.C] = 32, [RatioTerm.D] = 18 };
        terms[changed] = changed switch { RatioTerm.A => 18, RatioTerm.B => 10, RatioTerm.C => 36, _ => 20 };

        IReadOnlyDictionary<RatioTerm, BigDecimal> result = Proportion.Recalculate(terms, changed, locks, 10);

        Assert.Equal(expectedValue, result[expectedTerm].ToString(null, System.Globalization.CultureInfo.InvariantCulture));
        Assert.All(Enum.GetValues<RatioTerm>().Where(term => term != expectedTerm), term => Assert.Equal(terms[term], result[term]));
    }

    /// <summary>
    /// Verifies that a missing term is filled in when nothing has changed.
    /// </summary>
    [Fact]
    public void Recalculate_MissingTerm_FillsItIn()
    {
        Dictionary<RatioTerm, BigDecimal> terms = new() { [RatioTerm.A] = 1920, [RatioTerm.B] = 1080, [RatioTerm.C] = 1280, [RatioTerm.D] = 0 };

        IReadOnlyDictionary<RatioTerm, BigDecimal> result = Proportion.Recalculate(terms, null, RatioLocks.None, 10);

        Assert.Equal(new BigDecimal(720), result[RatioTerm.D]);
    }

    /// <summary>
    /// Verifies that nothing changes while two terms are zero, as on the old site.
    /// </summary>
    [Fact]
    public void Recalculate_TwoZeros_ChangesNothing()
    {
        Dictionary<RatioTerm, BigDecimal> terms = new() { [RatioTerm.A] = 0, [RatioTerm.B] = 9, [RatioTerm.C] = 0, [RatioTerm.D] = 18 };

        IReadOnlyDictionary<RatioTerm, BigDecimal> result = Proportion.Recalculate(terms, RatioTerm.B, RatioLocks.None, 10);

        Assert.Same(terms, result);
    }
}
