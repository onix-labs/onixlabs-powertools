using System.Globalization;
using System.Numerics;
using OnixLabs.Numerics;

namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents the formatting of calculator results for display, rounded to a number of significant digits.
/// </summary>
/// <remarks>
/// The output is always something the calculator can read back, so a result can be reused through <c>ans</c>.
/// </remarks>
internal static class NumberDisplay
{
    /// <summary>
    /// The smallest decimal exponent written out in full; anything smaller is written in scientific notation.
    /// </summary>
    private const int SmallestFixedExponent = -10;

    /// <summary>
    /// The largest decimal exponent written out in full; anything larger is written in scientific notation.
    /// </summary>
    private const int LargestFixedExponent = 30;

    /// <summary>
    /// Formats the specified value, rounded half away from zero to the specified number of significant digits, without trailing zeros.
    /// </summary>
    /// <param name="value">The value to format.</param>
    /// <param name="significantDigits">The most significant digits to show.</param>
    /// <returns>Returns the formatted value: in full when it's of a moderate size, such as <c>0.30103</c>, and in scientific notation otherwise,
    /// such as <c>6.02214076E+23</c>.</returns>
    public static string FormatSignificant(BigDecimal value, int significantDigits)
    {
        if (value.UnscaledValue.IsZero)
            return "0";

        string digits = BigInteger.Abs(value.UnscaledValue).ToString(CultureInfo.InvariantCulture);
        int exponent = digits.Length - 1 - value.Scale;

        if (digits.Length > significantDigits)
            digits = RoundDigits(digits, significantDigits, ref exponent);

        digits = digits.TrimEnd('0');
        string magnitude = exponent is >= SmallestFixedExponent and <= LargestFixedExponent ? WriteFixed(digits, exponent) : WriteScientific(digits, exponent);
        return value.UnscaledValue.Sign < 0 ? $"-{magnitude}" : magnitude;
    }

    /// <summary>
    /// Rounds a string of digits half away from zero to the specified length.
    /// </summary>
    /// <param name="digits">The digits to round, most significant first.</param>
    /// <param name="length">The number of digits to keep.</param>
    /// <param name="exponent">The decimal exponent of the first digit; incremented when rounding carries into a new digit, as 999 to 1000.</param>
    /// <returns>Returns the rounded digits.</returns>
    private static string RoundDigits(string digits, int length, ref int exponent)
    {
        BigInteger kept = BigInteger.Parse(digits.AsSpan(0, length), CultureInfo.InvariantCulture);

        if (digits[length] >= '5')
            kept++;

        string rounded = kept.ToString(CultureInfo.InvariantCulture);

        if (rounded.Length <= length)
            return rounded;

        exponent++;
        return rounded[..length];
    }

    /// <summary>
    /// Writes digits in full, placing the decimal point by the exponent of the first digit.
    /// </summary>
    /// <param name="digits">The significant digits, most significant first, without trailing zeros.</param>
    /// <param name="exponent">The decimal exponent of the first digit.</param>
    /// <returns>Returns the number written in full, such as <c>1500</c> or <c>0.0042</c>.</returns>
    private static string WriteFixed(string digits, int exponent)
    {
        if (exponent < 0)
            return $"0.{new string('0', -exponent - 1)}{digits}";

        int integerLength = exponent + 1;

        return digits.Length <= integerLength
            ? digits.PadRight(integerLength, '0')
            : $"{digits[..integerLength]}.{digits[integerLength..]}";
    }

    /// <summary>
    /// Writes digits in scientific notation.
    /// </summary>
    /// <param name="digits">The significant digits, most significant first, without trailing zeros.</param>
    /// <param name="exponent">The decimal exponent of the first digit.</param>
    /// <returns>Returns the number in scientific notation, such as <c>6.02214076E+23</c>.</returns>
    private static string WriteScientific(string digits, int exponent)
    {
        string mantissa = digits.Length is 1 ? digits : $"{digits[0]}.{digits[1..]}";
        string sign = exponent < 0 ? "-" : "+";
        return $"{mantissa}E{sign}{int.Abs(exponent)}";
    }
}
