using System.Numerics;
using OnixLabs.Numerics;

namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a calculator that evaluates expressions in the number type <typeparamref name="T"/>: how its numbers are read, divided, raised to
/// powers and shown, and the constants and functions it offers.
/// </summary>
/// <typeparam name="T">The number type calculations are carried out in.</typeparam>
internal abstract class NumberSystem<T> : ICalculatorEngine where T : INumber<T>
{
    /// <summary>
    /// The name an expression uses for the previous result.
    /// </summary>
    public const string AnswerName = "ans";

    /// <summary>
    /// The largest number whose factorial is computed, which keeps a mistyped expression from freezing the page.
    /// </summary>
    private const int LargestFactorial = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="NumberSystem{T}"/> class.
    /// </summary>
    /// <param name="constants">The constants that expressions can use.</param>
    /// <param name="functions">The functions that expressions can call.</param>
    protected NumberSystem(IReadOnlyList<CalculatorConstant<T>> constants, IReadOnlyList<CalculatorFunction<T>> functions)
    {
        this.Constants = constants.ToDictionary(constant => constant.Name, StringComparer.OrdinalIgnoreCase);
        this.Functions = functions.ToDictionary(function => function.Name, StringComparer.OrdinalIgnoreCase);
        this.Symbols = [.. constants.Select(constant => constant.ToSymbol()), .. functions.Select(function => function.ToSymbol())];
    }

    /// <inheritdoc/>
    public abstract string Name { get; }

    /// <inheritdoc/>
    public abstract string Summary { get; }

    /// <inheritdoc/>
    public IReadOnlyList<CalculatorSymbol> Symbols { get; }

    /// <summary>
    /// Gets the constants that expressions can use.
    /// </summary>
    /// <value>The constants, by name, matched without regard to case.</value>
    internal IReadOnlyDictionary<string, CalculatorConstant<T>> Constants { get; }

    /// <summary>
    /// Gets the functions that expressions can call.
    /// </summary>
    /// <value>The functions, by name, matched without regard to case.</value>
    internal IReadOnlyDictionary<string, CalculatorFunction<T>> Functions { get; }

    /// <inheritdoc/>
    public CalculationResult Evaluate(string expression, string? answer)
    {
        ExpressionNode root = ExpressionParser.Parse(expression);
        Dictionary<string, T> variables = new(StringComparer.OrdinalIgnoreCase);

        if (answer is not null)
            variables[AnswerName] = this.ParseNumber(answer);

        try
        {
            ExpressionEvaluator<T> evaluator = new(this, variables);
            return this.Present(evaluator.Evaluate(root));
        }
        catch (DivideByZeroException exception)
        {
            throw new ExpressionException("You can't divide by zero.", exception);
        }
        catch (ArithmeticException exception)
        {
            throw new ExpressionException("The result is too large for this number type.", exception);
        }
        catch (ArgumentException exception)
        {
            // Why: the numerics library guards its operations with argument checks; reaching one means the value is out of its range.
            throw new ExpressionException("This calculation is outside what this number type can represent.", exception);
        }
    }

    /// <summary>
    /// Reads a number literal, such as <c>0.1</c> or <c>6.02e23</c>.
    /// </summary>
    /// <param name="text">The literal to read.</param>
    /// <returns>Returns the number, as near to the literal as the number type allows.</returns>
    /// <exception cref="ExpressionException">Thrown when the text isn't a number.</exception>
    internal abstract T ParseNumber(string text);

    /// <summary>
    /// Divides one number by another.
    /// </summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by; never zero.</param>
    /// <returns>Returns the quotient.</returns>
    internal abstract T Divide(T dividend, T divisor);

    /// <summary>
    /// Raises a number to a power.
    /// </summary>
    /// <param name="base">The number to raise.</param>
    /// <param name="exponent">The power to raise it to.</param>
    /// <returns>Returns the power.</returns>
    /// <exception cref="ExpressionException">Thrown when the number type can't raise to this power.</exception>
    internal abstract T Power(T @base, T exponent);

    /// <summary>
    /// Converts a number to a <see cref="BigDecimal"/>, which holds it exactly.
    /// </summary>
    /// <param name="value">The number to convert; never infinite or not a number.</param>
    /// <returns>Returns the number as a <see cref="BigDecimal"/>.</returns>
    internal abstract BigDecimal ToBigDecimal(T value);

    /// <summary>
    /// Computes the factorial of a whole number.
    /// </summary>
    /// <param name="value">The number whose factorial is computed.</param>
    /// <returns>Returns the factorial.</returns>
    /// <exception cref="ExpressionException">Thrown when the number isn't a whole number from 0 to <see cref="LargestFactorial"/>.</exception>
    internal T Factorial(T value)
    {
        int count = this.ToInteger(value, 0, LargestFactorial, $"Factorials need a whole number from 0 to {LargestFactorial}.");
        T result = T.One;
        T factor = T.One;

        for (int step = 1; step <= count; step++, factor++)
            result *= factor;

        return result;
    }

    /// <summary>
    /// Converts a number to a whole number within the specified range, for an argument such as an exponent or a count of decimal places.
    /// </summary>
    /// <param name="value">The number to convert.</param>
    /// <param name="minimum">The smallest number allowed.</param>
    /// <param name="maximum">The largest number allowed.</param>
    /// <param name="message">The message to give when the number isn't a whole number in the range.</param>
    /// <returns>Returns the whole number.</returns>
    /// <exception cref="ExpressionException">Thrown when the number isn't a whole number from <paramref name="minimum"/> to <paramref name="maximum"/>.</exception>
    internal int ToInteger(T value, int minimum, int maximum, string message)
    {
        if (!T.IsFinite(value))
            throw new ExpressionException(message);

        return WholeNumber.Require(this.ToBigDecimal(value), minimum, maximum, message);
    }

    /// <summary>
    /// Formats a result for display.
    /// </summary>
    /// <param name="value">The result to format.</param>
    /// <returns>Returns the formatted result.</returns>
    /// <exception cref="ExpressionException">Thrown when the result isn't a number, as when taking the square root of a negative number.</exception>
    protected abstract CalculationResult Present(T value);
}
