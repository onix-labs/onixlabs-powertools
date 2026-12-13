using System.Globalization;
using System.Numerics;
using OnixLabs.Numerics;

namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a calculator that works in <see cref="BigDecimal"/>: exact decimal arithmetic of any size, with division and square roots
/// carried to a chosen number of decimal places.
/// </summary>
internal sealed class DecimalNumberSystem : NumberSystem<BigDecimal>
{
    /// <summary>
    /// The most decimal places a calculation can be carried to; the built-in constants are known to a little over this many.
    /// </summary>
    public const int MaximumDecimalPlaces = 1000;

    /// <summary>
    /// The largest exponent, either way, that a number can be raised to.
    /// </summary>
    private const int LargestExponent = 100_000;

    /// <summary>
    /// The most digits a power may have, which keeps a mistyped exponent from freezing the page.
    /// </summary>
    private const long LargestPowerDigits = 200_000;

    /// <summary>
    /// The number of significant digits in the short approximation of a long result.
    /// </summary>
    private const int ApproximationDigits = 20;

    /// <summary>
    /// The number of decimal places that division and square roots are carried to.
    /// </summary>
    private readonly int decimalPlaces;

    /// <summary>
    /// Initializes a new instance of the <see cref="DecimalNumberSystem"/> class.
    /// </summary>
    /// <param name="decimalPlaces">The number of decimal places that division and square roots are carried to.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="decimalPlaces"/> is negative or above <see cref="MaximumDecimalPlaces"/>.</exception>
    public DecimalNumberSystem(int decimalPlaces) : base(CreateConstants(decimalPlaces), CreateFunctions(decimalPlaces))
    {
        ArgumentOutOfRangeException.ThrowIfNegative(decimalPlaces);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(decimalPlaces, MaximumDecimalPlaces);
        this.decimalPlaces = decimalPlaces;
    }

    /// <inheritdoc/>
    public override string Name => "BigDecimal";

    /// <inheritdoc/>
    public override string Summary =>
        $"Exact decimals of any size: 0.1 + 0.2 is exactly 0.3, and 100! shows every digit. Division, roots and constants are rounded to {this.decimalPlaces} decimal places.";

    /// <inheritdoc/>
    internal override BigDecimal ParseNumber(string text) =>
        BigDecimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out BigDecimal value)
            ? value
            : throw new ExpressionException($"'{text}' isn't a number.");

    /// <inheritdoc/>
    internal override BigDecimal Divide(BigDecimal dividend, BigDecimal divisor) => DivideToPlaces(dividend, divisor, this.decimalPlaces);

    /// <inheritdoc/>
    internal override BigDecimal Power(BigDecimal @base, BigDecimal exponent)
    {
        const string message = "BigDecimal raises numbers to whole powers only, up to 100,000 either way. Switch to Float256 for fractional powers.";
        int power = WholeNumber.Require(exponent, -LargestExponent, LargestExponent, message);
        long digits = (long)BigInteger.Abs(@base.UnscaledValue).GetBitLength() * int.Abs(power) * 30103 / 100000;

        if (digits > LargestPowerDigits)
            throw new ExpressionException($"That power would have about {digits:N0} digits, which is more than this calculator shows.");

        BigDecimal magnitude = BigDecimal.Pow(@base, int.Abs(power));
        return power < 0 ? this.Divide(BigDecimal.One, magnitude) : magnitude;
    }

    /// <inheritdoc/>
    internal override BigDecimal ToBigDecimal(BigDecimal value) => value;

    /// <inheritdoc/>
    protected override CalculationResult Present(BigDecimal value)
    {
        string exact = BigDecimal.TrimTrailingZeros(value).ToString(null, CultureInfo.InvariantCulture);
        string approximation = NumberDisplay.FormatSignificant(value, ApproximationDigits);
        return new CalculationResult { Value = exact, Approximation = approximation.Contains('E', StringComparison.Ordinal) ? approximation : null };
    }

    /// <summary>
    /// Divides one number by another, carrying the quotient to at least the specified number of decimal places.
    /// </summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by.</param>
    /// <param name="decimalPlaces">The number of decimal places to carry the quotient to, unless the dividend already has more.</param>
    /// <returns>Returns the quotient, rounded half to even, without trailing zeros.</returns>
    private static BigDecimal DivideToPlaces(BigDecimal dividend, BigDecimal divisor, int decimalPlaces)
    {
        BigDecimal widened = BigDecimal.SetScale(dividend, int.Max(dividend.Scale, decimalPlaces));
        return BigDecimal.TrimTrailingZeros(BigDecimal.Divide(widened, divisor));
    }

    /// <summary>
    /// Computes the square root of a number, truncated to the specified number of decimal places.
    /// </summary>
    /// <param name="value">The number whose square root is computed.</param>
    /// <param name="decimalPlaces">The number of decimal places to compute.</param>
    /// <returns>Returns the square root.</returns>
    /// <exception cref="ExpressionException">Thrown when the number is negative.</exception>
    private static BigDecimal SquareRoot(BigDecimal value, int decimalPlaces)
    {
        if (value < BigDecimal.Zero)
            throw new ExpressionException("Negative numbers have no real square root.");

        // Why: sqrt(u × 10^-s) to p places is isqrt(u × 10^(2p - s)) × 10^-p, which needs only whole-number arithmetic.
        int shift = (2 * decimalPlaces) - value.Scale;

        BigInteger radicand = shift >= 0
            ? value.UnscaledValue * BigInteger.Pow(10, shift)
            : value.UnscaledValue / BigInteger.Pow(10, -shift);

        return BigDecimal.TrimTrailingZeros(new BigDecimal(IntegerSquareRoot(radicand), decimalPlaces));
    }

    /// <summary>
    /// Computes the integer square root of a non-negative whole number by Newton's method.
    /// </summary>
    /// <param name="value">The number whose integer square root is computed.</param>
    /// <returns>Returns the largest whole number whose square doesn't exceed <paramref name="value"/>.</returns>
    private static BigInteger IntegerSquareRoot(BigInteger value)
    {
        if (value < 2)
            return value;

        BigInteger estimate = BigInteger.One << (int)((value.GetBitLength() + 1) / 2);

        while (true)
        {
            BigInteger next = (estimate + (value / estimate)) >> 1;

            if (next >= estimate)
                return estimate;

            estimate = next;
        }
    }

    /// <summary>
    /// Creates the constants, rounded to the specified number of decimal places.
    /// </summary>
    /// <param name="decimalPlaces">The number of decimal places to round to.</param>
    /// <returns>Returns the constants.</returns>
    private static CalculatorConstant<BigDecimal>[] CreateConstants(int decimalPlaces) =>
    [
        new() { Name = "pi", Description = "π, the ratio of a circle's circumference to its diameter.", Value = Round(BigDecimal.Pi, decimalPlaces) },
        new() { Name = "e", Description = "Euler's number, the base of natural logarithms.", Value = Round(BigDecimal.E, decimalPlaces) },
        new() { Name = "tau", Description = "τ, a full turn in radians: 2π.", Value = Round(BigDecimal.Tau, decimalPlaces) }
    ];

    /// <summary>
    /// Creates the functions, with roots carried to the specified number of decimal places.
    /// </summary>
    /// <param name="decimalPlaces">The number of decimal places that roots are carried to.</param>
    /// <returns>Returns the functions.</returns>
    private static CalculatorFunction<BigDecimal>[] CreateFunctions(int decimalPlaces) =>
    [
        CalculatorFunction<BigDecimal>.OfOne("abs", "The absolute value: the number without its sign.", BigDecimal.Abs),
        CalculatorFunction<BigDecimal>.OfOne("sqrt", "The square root.", value => SquareRoot(value, decimalPlaces)),
        new()
        {
            Name = "round",
            Parameters = "x, places",
            Description = "Rounds to a number of decimal places (none if left out), with halves rounded away from zero.",
            MinimumArguments = 1,
            MaximumArguments = 2,
            Invoke = arguments => Round(arguments[0], arguments.Count is 2 ? RequirePlaces(arguments[1]) : 0)
        },
        CalculatorFunction<BigDecimal>.OfOne("floor", "Rounds down to a whole number.", BigDecimal.Floor),
        CalculatorFunction<BigDecimal>.OfOne("ceil", "Rounds up to a whole number.", BigDecimal.Ceiling),
        CalculatorFunction<BigDecimal>.OfOne("trunc", "Drops the fractional part.", BigDecimal.Truncate),
        CalculatorFunction<BigDecimal>.OfTwo("min", "x, y", "The smaller of two numbers.", (left, right) => left <= right ? left : right),
        CalculatorFunction<BigDecimal>.OfTwo("max", "x, y", "The larger of two numbers.", (left, right) => left >= right ? left : right)
    ];

    /// <summary>
    /// Rounds a number to the specified number of decimal places, with halves rounded away from zero.
    /// </summary>
    /// <param name="value">The number to round.</param>
    /// <param name="decimalPlaces">The number of decimal places to keep.</param>
    /// <returns>Returns the rounded number, without trailing zeros.</returns>
    private static BigDecimal Round(BigDecimal value, int decimalPlaces) =>
        BigDecimal.TrimTrailingZeros(BigDecimal.Round(value, decimalPlaces, MidpointRounding.AwayFromZero));

    /// <summary>
    /// Requires a count of decimal places to be a whole number in range.
    /// </summary>
    /// <param name="value">The count to check.</param>
    /// <returns>Returns the count.</returns>
    /// <exception cref="ExpressionException">Thrown when the count isn't a whole number from 0 to <see cref="MaximumDecimalPlaces"/>.</exception>
    private static int RequirePlaces(BigDecimal value) =>
        WholeNumber.Require(value, 0, MaximumDecimalPlaces, $"The number of decimal places must be a whole number from 0 to {MaximumDecimalPlaces}.");
}
