namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents the result of evaluating a calculator expression.
/// </summary>
internal sealed record CalculationResult
{
    /// <summary>
    /// Gets the result, formatted for display.
    /// </summary>
    /// <value>The result as text the calculator can read back, such as <c>0.3</c> or <c>6.02214076E+23</c>.</value>
    public required string Value { get; init; }

    /// <summary>
    /// Gets a short approximation of a result too long to take in at a glance.
    /// </summary>
    /// <value>The result in scientific notation, such as <c>9.3326215443944152682E+157</c>, or <see langword="null"/> when the result is short enough.</value>
    public string? Approximation { get; init; }

    /// <summary>
    /// Gets the number of digits in the result.
    /// </summary>
    /// <value>The count of decimal digits in <see cref="Value"/>, ignoring any sign, decimal point or exponent.</value>
    public int DigitCount => this.Value.TakeWhile(character => character is not 'E').Count(char.IsAsciiDigit);
}
