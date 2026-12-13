namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Defines a calculator that evaluates expressions in one number type.
/// </summary>
internal interface ICalculatorEngine
{
    /// <summary>
    /// Gets the name of the number type, as offered to the person choosing one.
    /// </summary>
    /// <value>A short name, such as <c>BigDecimal</c>.</value>
    string Name { get; }

    /// <summary>
    /// Gets what the number type is good for, and where its limits are.
    /// </summary>
    /// <value>A sentence or two in plain words.</value>
    string Summary { get; }

    /// <summary>
    /// Gets the constants and functions that expressions can use.
    /// </summary>
    /// <value>The constants, then the functions, each in the order they're listed in the reference.</value>
    IReadOnlyList<CalculatorSymbol> Symbols { get; }

    /// <summary>
    /// Evaluates the specified expression.
    /// </summary>
    /// <param name="expression">The expression to evaluate, such as <c>sqrt(2) * pi</c>.</param>
    /// <param name="answer">The previous result, which the expression can use as <c>ans</c>, or <see langword="null"/> if there isn't one.</param>
    /// <returns>Returns the result of the expression.</returns>
    /// <exception cref="ExpressionException">Thrown when the expression isn't well formed, or can't be evaluated.</exception>
    CalculationResult Evaluate(string expression, string? answer);
}
