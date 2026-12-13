using System.Globalization;
using System.Numerics;
using Microsoft.AspNetCore.Components;
using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Ratios;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the ratio calculator: A : B = C : D kept true as its terms change, by the old onixlabs.io calculator's rules.
/// </summary>
/// <remarks>
/// As on the old site, stepping a term with its + or − button recalculates at once; a typed term is recalculated from when Calculate is pressed.
/// </remarks>
public sealed partial class RatioCalculatorPage : ComponentBase
{
    /// <summary>
    /// The number of decimal places a recalculated term is given to.
    /// </summary>
    private const int DecimalPlaces = 10;

    /// <summary>
    /// The four terms, by term, starting at 1920 : 1080 = 1280 : 720.
    /// </summary>
    private IReadOnlyDictionary<RatioTerm, BigDecimal> terms = new Dictionary<RatioTerm, BigDecimal>
    {
        [RatioTerm.A] = 1920,
        [RatioTerm.B] = 1080,
        [RatioTerm.C] = 1280,
        [RatioTerm.D] = 720
    };

    /// <summary>
    /// The terms' labels, as the old site named them.
    /// </summary>
    private static readonly Dictionary<RatioTerm, string> TermNames = new()
    {
        [RatioTerm.A] = "First antecedent (A)",
        [RatioTerm.B] = "First consequent (B)",
        [RatioTerm.C] = "Second antecedent (C)",
        [RatioTerm.D] = "Second consequent (D)"
    };

    /// <summary>
    /// The lock buttons, in the order they sit under the first ratio: the antecedents' under A, the consequents' under B.
    /// </summary>
    private static readonly (RatioLocks Pair, string Label)[] LockNames =
        [(RatioLocks.Antecedents, "Lock the antecedents, A and C, together"), (RatioLocks.Consequents, "Lock the consequents, B and D, together")];

    /// <summary>
    /// The term changed most recently, or <see langword="null"/> since the last calculation.
    /// </summary>
    private RatioTerm? changed;

    /// <summary>
    /// Which pairs of terms are locked together.
    /// </summary>
    private RatioLocks locks;

    /// <summary>
    /// Gets A : B in its lowest whole-number terms.
    /// </summary>
    /// <value>The reduced ratio, such as <c>16 : 9</c>, or <see langword="null"/> if both are zero.</value>
    private string? Simplest =>
        Proportion.TrySimplify(this.terms[RatioTerm.A], this.terms[RatioTerm.B], out (BigInteger Left, BigInteger Right) ratio)
            ? $"{ratio.Left.ToString(CultureInfo.InvariantCulture)} : {ratio.Right.ToString(CultureInfo.InvariantCulture)}"
            : null;

    /// <summary>
    /// Records a term as it's typed or stepped.
    /// </summary>
    /// <param name="term">The term that changed.</param>
    /// <param name="value">The term's new value.</param>
    private void SetTerm(RatioTerm term, BigDecimal value)
    {
        this.terms = new Dictionary<RatioTerm, BigDecimal>(this.terms) { [term] = value };
        this.changed = term;
    }

    /// <summary>
    /// Recalculates straight after a term is stepped, as the old site's + and − buttons did.
    /// </summary>
    private void OnStepped() => this.terms = Proportion.Recalculate(this.terms, this.changed, this.locks, DecimalPlaces);

    /// <summary>
    /// Locks a pair of terms together, or unlocks them, and recalculates.
    /// </summary>
    /// <param name="pair">The pair to lock or unlock.</param>
    private void ToggleLock(RatioLocks pair)
    {
        this.locks ^= pair;
        this.Calculate();
    }

    /// <summary>
    /// Recalculates from the term changed most recently, then forgets it.
    /// </summary>
    private void Calculate()
    {
        this.terms = Proportion.Recalculate(this.terms, this.changed, this.locks, DecimalPlaces);
        this.changed = null;
    }
}
