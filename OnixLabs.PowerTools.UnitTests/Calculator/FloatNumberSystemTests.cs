using OnixLabs.PowerTools.Tools.Calculator;

namespace OnixLabs.PowerTools.UnitTests.Calculator;

/// <summary>
/// Verifies the Float256 calculator: scientific functions and display to its precision.
/// </summary>
public sealed class FloatNumberSystemTests
{
    /// <summary>
    /// The Float256 calculator under test.
    /// </summary>
    private readonly ICalculatorEngine calculator = CalculatorEngines.Create(CalculatorEngines.DefaultDecimalPlaces).Single(engine => engine.Name == "Float256");

    /// <summary>
    /// Verifies that results are shown to the type's precision, without the noise in its last binary digits.
    /// </summary>
    /// <param name="expression">The expression to evaluate.</param>
    /// <param name="expected">The expected result.</param>
    [Theory]
    [InlineData("0.1 + 0.2", "0.3")]
    [InlineData("sqrt(2)", "1.414213562373095048801688724209698078569671875376948073176679737990732")]
    [InlineData("pi", "3.141592653589793238462643383279502884197169399375105820974944592307816")]
    [InlineData("ln(e)", "1")]
    [InlineData("log(1000)", "3")]
    [InlineData("log(8, 2)", "3")]
    [InlineData("2 ^ 0.5 * 2 ^ 0.5", "2")]
    [InlineData("1e300 * 1e300", "1E+600")]
    [InlineData("1 / 3e20", "3.333333333333333333333333333333333333333333333333333333333333333333333E-21")]
    public void Evaluate_WellFormedExpression_ReturnsResultToSeventyDigits(string expression, string expected)
    {
        CalculationResult result = this.calculator.Evaluate(expression, null);

        Assert.Equal(expected, result.Value);
    }

    /// <summary>
    /// Verifies that results that aren't real numbers give a message rather than show NaN.
    /// </summary>
    /// <param name="expression">The expression to evaluate.</param>
    [Theory]
    [InlineData("sqrt(-1)")]
    [InlineData("ln(-1)")]
    [InlineData("1 / 0")]
    public void Evaluate_UndefinedResult_ThrowsExpressionException(string expression) =>
        Assert.Throws<ExpressionException>(() => this.calculator.Evaluate(expression, null));
}
