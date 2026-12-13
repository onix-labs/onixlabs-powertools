namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Specifies what a calculator key does.
/// </summary>
internal enum CalculatorKeyKind
{
    /// <summary>
    /// Types a digit or part of a number; after equals, it starts a new calculation.
    /// </summary>
    Digit,

    /// <summary>
    /// Types an operator; after equals, it carries on from the answer.
    /// </summary>
    Operator,

    /// <summary>
    /// Types a function, constant or bracket; after equals, it starts a new calculation.
    /// </summary>
    Function,

    /// <summary>
    /// Deletes the character before the cursor.
    /// </summary>
    Delete,

    /// <summary>
    /// Clears the expression.
    /// </summary>
    Clear,

    /// <summary>
    /// Keeps the result in the history, where it becomes the previous answer.
    /// </summary>
    Equals
}
