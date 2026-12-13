namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Specifies the arithmetic operations that combine two values.
/// </summary>
internal enum BinaryOperator
{
    /// <summary>
    /// Adds the right operand to the left.
    /// </summary>
    Add,

    /// <summary>
    /// Subtracts the right operand from the left.
    /// </summary>
    Subtract,

    /// <summary>
    /// Multiplies the left operand by the right.
    /// </summary>
    Multiply,

    /// <summary>
    /// Divides the left operand by the right.
    /// </summary>
    Divide,

    /// <summary>
    /// Computes the remainder of dividing the left operand by the right.
    /// </summary>
    Remainder,

    /// <summary>
    /// Raises the left operand to the power of the right.
    /// </summary>
    Power
}
