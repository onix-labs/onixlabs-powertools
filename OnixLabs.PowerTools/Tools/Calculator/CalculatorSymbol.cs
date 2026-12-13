namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a constant or function the calculator understands, as listed in its reference.
/// </summary>
internal sealed record CalculatorSymbol
{
    /// <summary>
    /// Gets how the symbol is written, with its parameters if it's a function.
    /// </summary>
    /// <value>The symbol's signature, such as <c>pi</c> or <c>round(x, places)</c>.</value>
    public required string Signature { get; init; }

    /// <summary>
    /// Gets the text to insert into an expression to use the symbol.
    /// </summary>
    /// <value>The symbol's name, followed by an opening parenthesis if it's a function, such as <c>pi</c> or <c>round(</c>.</value>
    public required string Insertion { get; init; }

    /// <summary>
    /// Gets what the symbol is or does.
    /// </summary>
    /// <value>A short description in plain words.</value>
    public required string Description { get; init; }
}
