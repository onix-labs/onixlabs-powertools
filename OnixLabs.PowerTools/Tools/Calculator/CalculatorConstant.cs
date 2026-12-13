namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a named constant that calculator expressions can use, such as <c>pi</c>.
/// </summary>
/// <typeparam name="T">The number type the constant is held in.</typeparam>
internal sealed record CalculatorConstant<T>
{
    /// <summary>
    /// Gets the name the constant is written as.
    /// </summary>
    /// <value>A lower-case name, such as <c>pi</c>.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets what the constant is.
    /// </summary>
    /// <value>A short description in plain words.</value>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the constant's value.
    /// </summary>
    /// <value>The value, to the precision of the number type.</value>
    public required T Value { get; init; }

    /// <summary>
    /// Creates this constant's entry in the calculator's reference.
    /// </summary>
    /// <returns>Returns the constant's symbol.</returns>
    public CalculatorSymbol ToSymbol() => new() { Signature = this.Name, Insertion = this.Name, Description = this.Description };
}
