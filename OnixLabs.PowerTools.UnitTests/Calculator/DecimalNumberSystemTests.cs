using OnixLabs.PowerTools.Tools.Calculator;

namespace OnixLabs.PowerTools.UnitTests.Calculator;

/// <summary>
/// Verifies the BigDecimal calculator: parsing, precedence and exact arithmetic.
/// </summary>
public sealed class DecimalNumberSystemTests
{
    /// <summary>
    /// The calculator under test, carrying division to 20 decimal places.
    /// </summary>
    private readonly DecimalNumberSystem calculator = new(20);

    /// <summary>
    /// Verifies that expressions are evaluated with the usual precedence and exact decimal arithmetic.
    /// </summary>
    /// <param name="expression">The expression to evaluate.</param>
    /// <param name="expected">The expected result.</param>
    [Theory]
    [InlineData("0.1 + 0.2", "0.3")]
    [InlineData("1 + 2 * 3", "7")]
    [InlineData("(1 + 2) * 3", "9")]
    [InlineData("-2^2", "-4")]
    [InlineData("2^3^2", "512")]
    [InlineData("2^-2", "0.25")]
    [InlineData("10 % 3", "1")]
    [InlineData("1 / 3", "0.33333333333333333333")]
    [InlineData("2pi", "6.28318530717958647692")]
    [InlineData("3(4 + 5)", "27")]
    [InlineData("5!", "120")]
    [InlineData("0!", "1")]
    [InlineData("1.5e3", "1500")]
    [InlineData("2 × 3 ÷ 4 − 1", "0.5")]
    [InlineData("sqrt(2)", "1.4142135623730950488")]
    [InlineData("sqrt(16)", "4")]
    [InlineData("round(2.5)", "3")]
    [InlineData("round(pi, 4)", "3.1416")]
    [InlineData("max(3, -7) + min(3, -7)", "-4")]
    [InlineData("abs(-12.5)", "12.5")]
    public void Evaluate_WellFormedExpression_ReturnsExactResult(string expression, string expected)
    {
        CalculationResult result = this.calculator.Evaluate(expression, null);

        Assert.Equal(expected, result.Value);
    }

    /// <summary>
    /// Verifies that a large factorial is exact to the last digit, with a short approximation alongside.
    /// </summary>
    [Fact]
    public void Evaluate_LargeFactorial_ReturnsEveryDigitAndAnApproximation()
    {
        CalculationResult result = this.calculator.Evaluate("100!", null);

        Assert.Equal(158, result.DigitCount);
        Assert.StartsWith("93326215443944152681", result.Value, StringComparison.Ordinal);
        Assert.Equal("9.3326215443944152682E+157", result.Approximation);
    }

    /// <summary>
    /// Verifies that the previous answer can be used as <c>ans</c>.
    /// </summary>
    [Fact]
    public void Evaluate_WithAnswer_UsesItAsAns()
    {
        CalculationResult result = this.calculator.Evaluate("ans * 2", "21");

        Assert.Equal("42", result.Value);
    }

    /// <summary>
    /// Verifies that expressions that can't be evaluated give a message rather than crash.
    /// </summary>
    /// <param name="expression">The expression to evaluate.</param>
    [Theory]
    [InlineData("")]
    [InlineData("1 +")]
    [InlineData("(1 + 2")]
    [InlineData("1 / 0")]
    [InlineData("5 % 0")]
    [InlineData("2 ^ 0.5")]
    [InlineData("sqrt(-1)")]
    [InlineData("(-1)!")]
    [InlineData("2.5!")]
    [InlineData("foo")]
    [InlineData("sqrt")]
    [InlineData("sqrt(1, 2)")]
    [InlineData("ans")]
    [InlineData("1..2")]
    [InlineData("1 $ 2")]
    [InlineData("10 ^ 1000000")]
    public void Evaluate_InvalidExpression_ThrowsExpressionException(string expression) =>
        Assert.Throws<ExpressionException>(() => this.calculator.Evaluate(expression, null));
}
