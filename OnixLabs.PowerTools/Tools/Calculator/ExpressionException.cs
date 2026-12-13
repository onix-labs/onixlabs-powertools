namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents an error in a calculator expression, or in evaluating it, that can be shown to the person who wrote it.
/// </summary>
internal sealed class ExpressionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionException"/> class.
    /// </summary>
    /// <param name="message">A message that explains the problem in plain words.</param>
    /// <param name="position">The zero-based position in the expression where the problem was found, if it has one.</param>
    public ExpressionException(string message, int? position = null) : base(message)
    {
        this.Position = position;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionException"/> class.
    /// </summary>
    /// <param name="message">A message that explains the problem in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public ExpressionException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>
    /// Gets the position in the expression where the problem was found.
    /// </summary>
    /// <value>The zero-based position of the offending character, or <see langword="null"/> when the problem has no single position.</value>
    public int? Position { get; }
}
