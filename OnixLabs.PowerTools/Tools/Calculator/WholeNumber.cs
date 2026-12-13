using OnixLabs.Numerics;

namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents the checks on arguments that must be whole numbers, such as an exponent or a count of decimal places.
/// </summary>
internal static class WholeNumber
{
    /// <summary>
    /// Converts a number to a whole number within the specified range.
    /// </summary>
    /// <param name="value">The number to convert.</param>
    /// <param name="minimum">The smallest number allowed.</param>
    /// <param name="maximum">The largest number allowed.</param>
    /// <param name="message">The message to give when the number isn't a whole number in the range.</param>
    /// <returns>Returns the whole number.</returns>
    /// <exception cref="ExpressionException">Thrown when the number isn't a whole number from <paramref name="minimum"/> to <paramref name="maximum"/>.</exception>
    public static int Require(BigDecimal value, int minimum, int maximum, string message)
    {
        if (!BigDecimal.IsInteger(value) || value < minimum || value > maximum)
            throw new ExpressionException(message);

        return (int)value;
    }
}
