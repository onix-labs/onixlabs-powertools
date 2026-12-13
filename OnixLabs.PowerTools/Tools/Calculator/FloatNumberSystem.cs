using System.Globalization;
using System.Numerics;
using OnixLabs.Numerics;

namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a calculator that works in an extended-precision binary floating-point type, such as <see cref="Float256"/>, with the full set
/// of scientific functions.
/// </summary>
/// <typeparam name="T">The floating-point type calculations are carried out in.</typeparam>
internal sealed class FloatNumberSystem<T> : NumberSystem<T> where T : IFloatingPointIeee754<T>
{
    /// <summary>
    /// The number of significant digits that results are shown to.
    /// </summary>
    private readonly int significantDigits;

    /// <summary>
    /// The conversion of a finite value to a <see cref="BigDecimal"/>, which the numerics library provides for each type.
    /// </summary>
    private readonly Func<T, BigDecimal> toBigDecimal;

    /// <summary>
    /// Initializes a new instance of the <see cref="FloatNumberSystem{T}"/> class.
    /// </summary>
    /// <param name="name">The name of the floating-point type.</param>
    /// <param name="summary">What the type is good for, and where its limits are.</param>
    /// <param name="significantDigits">The number of significant digits the type holds reliably, which results are shown to.</param>
    /// <param name="toBigDecimal">The conversion of a finite value to a <see cref="BigDecimal"/>.</param>
    public FloatNumberSystem(string name, string summary, int significantDigits, Func<T, BigDecimal> toBigDecimal)
        : base(CreateConstants(), CreateFunctions(toBigDecimal))
    {
        this.Name = name;
        this.Summary = summary;
        this.significantDigits = significantDigits;
        this.toBigDecimal = toBigDecimal;
    }

    /// <inheritdoc/>
    public override string Name { get; }

    /// <inheritdoc/>
    public override string Summary { get; }

    /// <inheritdoc/>
    internal override T ParseNumber(string text) =>
        T.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out T? value)
            ? value
            : throw new ExpressionException($"'{text}' isn't a number.");

    /// <inheritdoc/>
    internal override T Divide(T dividend, T divisor) => dividend / divisor;

    /// <inheritdoc/>
    internal override T Power(T @base, T exponent) => T.Pow(@base, exponent);

    /// <inheritdoc/>
    internal override BigDecimal ToBigDecimal(T value) => this.toBigDecimal(value);

    /// <inheritdoc/>
    protected override CalculationResult Present(T value)
    {
        if (T.IsNaN(value))
            throw new ExpressionException("The result isn't a real number, as with the square root or logarithm of a negative number.");

        if (T.IsInfinity(value))
            throw new ExpressionException($"The result is too large for {this.Name}.");

        return new CalculationResult { Value = NumberDisplay.FormatSignificant(this.toBigDecimal(value), this.significantDigits) };
    }

    /// <summary>
    /// Creates the constants.
    /// </summary>
    /// <returns>Returns the constants.</returns>
    private static CalculatorConstant<T>[] CreateConstants() =>
    [
        new() { Name = "pi", Description = "π, the ratio of a circle's circumference to its diameter.", Value = T.Pi },
        new() { Name = "e", Description = "Euler's number, the base of natural logarithms.", Value = T.E },
        new() { Name = "tau", Description = "τ, a full turn in radians: 2π.", Value = T.Tau }
    ];

    /// <summary>
    /// Creates the functions. Angles are in radians.
    /// </summary>
    /// <param name="toBigDecimal">The conversion of a finite value to a <see cref="BigDecimal"/>, for arguments that must be whole numbers.</param>
    /// <returns>Returns the functions.</returns>
    private static CalculatorFunction<T>[] CreateFunctions(Func<T, BigDecimal> toBigDecimal) =>
    [
        CalculatorFunction<T>.OfOne("abs", "The absolute value: the number without its sign.", T.Abs),
        CalculatorFunction<T>.OfOne("sqrt", "The square root.", T.Sqrt),
        CalculatorFunction<T>.OfOne("cbrt", "The cube root.", T.Cbrt),
        CalculatorFunction<T>.OfTwo("root", "x, n", "The nth root.", (value, n) => T.RootN(value, RequireWhole(n, -10_000, 10_000, toBigDecimal))),
        CalculatorFunction<T>.OfTwo("pow", "x, y", "x raised to the power y; the same as x^y.", T.Pow),
        CalculatorFunction<T>.OfOne("exp", "e raised to the power x.", T.Exp),
        CalculatorFunction<T>.OfOne("ln", "The natural logarithm (base e).", T.Log),
        new()
        {
            Name = "log",
            Parameters = "x, base",
            Description = "The logarithm to a base, or base 10 if it's left out.",
            MinimumArguments = 1,
            MaximumArguments = 2,
            Invoke = arguments => arguments.Count is 2 ? T.Log(arguments[0], arguments[1]) : T.Log10(arguments[0])
        },
        CalculatorFunction<T>.OfOne("log2", "The binary logarithm (base 2).", T.Log2),
        CalculatorFunction<T>.OfOne("sin", "The sine of an angle in radians.", T.Sin),
        CalculatorFunction<T>.OfOne("cos", "The cosine of an angle in radians.", T.Cos),
        CalculatorFunction<T>.OfOne("tan", "The tangent of an angle in radians.", T.Tan),
        CalculatorFunction<T>.OfOne("asin", "The angle, in radians, whose sine is x.", T.Asin),
        CalculatorFunction<T>.OfOne("acos", "The angle, in radians, whose cosine is x.", T.Acos),
        CalculatorFunction<T>.OfOne("atan", "The angle, in radians, whose tangent is x.", T.Atan),
        CalculatorFunction<T>.OfTwo("atan2", "y, x", "The angle, in radians, from the x-axis to the point (x, y).", T.Atan2),
        CalculatorFunction<T>.OfOne("sinh", "The hyperbolic sine.", T.Sinh),
        CalculatorFunction<T>.OfOne("cosh", "The hyperbolic cosine.", T.Cosh),
        CalculatorFunction<T>.OfOne("tanh", "The hyperbolic tangent.", T.Tanh),
        CalculatorFunction<T>.OfOne("asinh", "The inverse hyperbolic sine.", T.Asinh),
        CalculatorFunction<T>.OfOne("acosh", "The inverse hyperbolic cosine.", T.Acosh),
        CalculatorFunction<T>.OfOne("atanh", "The inverse hyperbolic tangent.", T.Atanh),
        CalculatorFunction<T>.OfTwo("hypot", "x, y", "The length of the hypotenuse: the square root of x² + y².", T.Hypot),
        new()
        {
            Name = "round",
            Parameters = "x, places",
            Description = "Rounds to a number of decimal places (none if left out), with halves rounded away from zero.",
            MinimumArguments = 1,
            MaximumArguments = 2,
            Invoke = arguments => arguments.Count is 2
                ? T.Round(arguments[0], RequireWhole(arguments[1], 0, 70, toBigDecimal), MidpointRounding.AwayFromZero)
                : T.Round(arguments[0], MidpointRounding.AwayFromZero)
        },
        CalculatorFunction<T>.OfOne("floor", "Rounds down to a whole number.", T.Floor),
        CalculatorFunction<T>.OfOne("ceil", "Rounds up to a whole number.", T.Ceiling),
        CalculatorFunction<T>.OfOne("trunc", "Drops the fractional part.", T.Truncate),
        CalculatorFunction<T>.OfTwo("min", "x, y", "The smaller of two numbers.", T.Min),
        CalculatorFunction<T>.OfTwo("max", "x, y", "The larger of two numbers.", T.Max)
    ];

    /// <summary>
    /// Requires a function's argument to be a whole number in range.
    /// </summary>
    /// <param name="value">The argument to check.</param>
    /// <param name="minimum">The smallest number allowed.</param>
    /// <param name="maximum">The largest number allowed.</param>
    /// <param name="toBigDecimal">The conversion of a finite value to a <see cref="BigDecimal"/>.</param>
    /// <returns>Returns the argument as a whole number.</returns>
    /// <exception cref="ExpressionException">Thrown when the argument isn't a whole number from <paramref name="minimum"/> to <paramref name="maximum"/>.</exception>
    private static int RequireWhole(T value, int minimum, int maximum, Func<T, BigDecimal> toBigDecimal)
    {
        string message = $"This argument must be a whole number from {minimum} to {maximum}.";
        return T.IsFinite(value) ? WholeNumber.Require(toBigDecimal(value), minimum, maximum, message) : throw new ExpressionException(message);
    }
}
