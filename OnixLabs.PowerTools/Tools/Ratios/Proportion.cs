using System.Numerics;
using OnixLabs.Numerics;

namespace OnixLabs.PowerTools.Tools.Ratios;

/// <summary>
/// Represents the arithmetic of a proportion, A : B = C : D, in exact decimals.
/// </summary>
internal static class Proportion
{
    /// <summary>
    /// Keeps a proportion true after one of its terms changes, by recalculating another, as the old onixlabs.io ratio calculator did.
    /// </summary>
    /// <remarks>
    /// With the antecedents (A and C) locked together, changing one recalculates the other; with the consequents (B and D) locked, likewise.
    /// Otherwise a missing term is filled in, or changing a term recalculates its partner in the same ratio: B recalculates A, A recalculates B,
    /// D recalculates C, and C recalculates D. Nothing changes while two or more terms are zero.
    /// </remarks>
    /// <param name="terms">The four terms, by term.</param>
    /// <param name="changed">The term that changed, or <see langword="null"/> if none did, which fills in a missing term or recalculates D.</param>
    /// <param name="locks">Which pairs of terms are locked together.</param>
    /// <param name="decimalPlaces">The number of decimal places to carry the division to.</param>
    /// <returns>Returns the terms with the recalculated one updated, or the terms unchanged if there's nothing it can be calculated from.</returns>
    public static IReadOnlyDictionary<RatioTerm, BigDecimal> Recalculate(
        IReadOnlyDictionary<RatioTerm, BigDecimal> terms,
        RatioTerm? changed,
        RatioLocks locks,
        int decimalPlaces)
    {
        if (terms.Values.Count(term => term == BigDecimal.Zero) >= 2)
            return terms;

        RatioTerm target = ChooseTarget(terms, changed, locks);

        if (!TrySolve(target, terms, decimalPlaces, out BigDecimal result))
            return terms;

        return new Dictionary<RatioTerm, BigDecimal>(terms) { [target] = result };
    }

    /// <summary>
    /// Finds the missing term of a proportion from the other three, using A × D = B × C.
    /// </summary>
    /// <param name="unknown">The term to find.</param>
    /// <param name="terms">The four terms, by term; the value given for the unknown one is ignored.</param>
    /// <param name="decimalPlaces">The number of decimal places to carry the division to.</param>
    /// <param name="result">When this method returns, contains the missing term, or zero if it can't be found.</param>
    /// <returns>Returns <see langword="true"/> if the term was found; otherwise, <see langword="false"/>, when the term it's divided by is zero.</returns>
    public static bool TrySolve(RatioTerm unknown, IReadOnlyDictionary<RatioTerm, BigDecimal> terms, int decimalPlaces, out BigDecimal result)
    {
        (BigDecimal left, BigDecimal right, BigDecimal divisor) = unknown switch
        {
            RatioTerm.A => (terms[RatioTerm.B], terms[RatioTerm.C], terms[RatioTerm.D]),
            RatioTerm.B => (terms[RatioTerm.A], terms[RatioTerm.D], terms[RatioTerm.C]),
            RatioTerm.C => (terms[RatioTerm.A], terms[RatioTerm.D], terms[RatioTerm.B]),
            _ => (terms[RatioTerm.B], terms[RatioTerm.C], terms[RatioTerm.A])
        };

        if (divisor == BigDecimal.Zero)
        {
            result = BigDecimal.Zero;
            return false;
        }

        BigDecimal product = left * right;
        BigDecimal widened = BigDecimal.SetScale(product, int.Max(product.Scale, decimalPlaces));
        result = BigDecimal.TrimTrailingZeros(BigDecimal.Round(BigDecimal.Divide(widened, divisor), decimalPlaces, MidpointRounding.AwayFromZero));
        return true;
    }

    /// <summary>
    /// Reduces a ratio to its lowest whole-number terms, so 1920 : 1080 becomes 16 : 9 and 1.5 : 2 becomes 3 : 4.
    /// </summary>
    /// <param name="left">The first term of the ratio.</param>
    /// <param name="right">The second term of the ratio.</param>
    /// <param name="result">When this method returns, contains the reduced terms, or zeros if the ratio can't be reduced.</param>
    /// <returns>Returns <see langword="true"/> if the ratio was reduced; otherwise, <see langword="false"/>, when both terms are zero.</returns>
    public static bool TrySimplify(BigDecimal left, BigDecimal right, out (BigInteger Left, BigInteger Right) result)
    {
        // Why: at a common scale both terms are whole numbers, so the greatest common divisor reduces any finite decimal ratio.
        (BigInteger scaledLeft, BigInteger scaledRight) = BigDecimal.NormalizeUnscaledValues(left, right);
        BigInteger divisor = BigInteger.GreatestCommonDivisor(scaledLeft, scaledRight);

        if (divisor.IsZero)
        {
            result = (BigInteger.Zero, BigInteger.Zero);
            return false;
        }

        result = (scaledLeft / divisor, scaledRight / divisor);
        return true;
    }

    /// <summary>
    /// Chooses the term to recalculate after a change, by the old calculator's rules.
    /// </summary>
    /// <param name="terms">The four terms, by term.</param>
    /// <param name="changed">The term that changed, or <see langword="null"/> if none did.</param>
    /// <param name="locks">Which pairs of terms are locked together.</param>
    /// <returns>Returns the term to recalculate.</returns>
    private static RatioTerm ChooseTarget(IReadOnlyDictionary<RatioTerm, BigDecimal> terms, RatioTerm? changed, RatioLocks locks)
    {
        if (locks.HasFlag(RatioLocks.Antecedents) && changed is RatioTerm.A or RatioTerm.C)
            return changed is RatioTerm.A ? RatioTerm.C : RatioTerm.A;

        if (locks.HasFlag(RatioLocks.Consequents) && changed is RatioTerm.B or RatioTerm.D)
            return changed is RatioTerm.B ? RatioTerm.D : RatioTerm.B;

        if (terms[RatioTerm.A] == BigDecimal.Zero || changed is RatioTerm.B)
            return RatioTerm.A;

        if (terms[RatioTerm.B] == BigDecimal.Zero || changed is RatioTerm.A)
            return RatioTerm.B;

        return terms[RatioTerm.C] == BigDecimal.Zero || changed is RatioTerm.D ? RatioTerm.C : RatioTerm.D;
    }
}
