using System.Globalization;
using System.Numerics;
using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Calculator;

namespace OnixLabs.PowerTools.Tools.Numbers;

/// <summary>
/// Represents the dissection of a number with <see cref="NumberInfo"/>: its parts, what each .NET number type stores for it, and its formats.
/// </summary>
internal static class NumberAnatomy
{
    /// <summary>
    /// The number styles accepted: signs, a decimal point, thousands separators and an exponent.
    /// </summary>
    private const NumberStyles Styles = NumberStyles.Float | NumberStyles.AllowThousands;

    /// <summary>
    /// The number of significant digits an error is shown to.
    /// </summary>
    private const int ErrorDigits = 6;

    /// <summary>
    /// Reads a number, written with a point for decimals and optionally commas for thousands and an exponent, such as <c>-1,234.50e3</c>.
    /// </summary>
    /// <param name="text">The number as typed.</param>
    /// <param name="number">When this method returns, contains the number, or zero if the text isn't one.</param>
    /// <returns>Returns <see langword="true"/> if the text is a number; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(string text, out NumberInfo number)
    {
        // Why: NumberInfo.TryParse reads empty text as zero; an empty field isn't a number, so it's refused here first.
        if (string.IsNullOrWhiteSpace(text))
        {
            number = NumberInfo.Zero;
            return false;
        }

        return NumberInfo.TryParse(text.Trim(), Styles, CultureInfo.InvariantCulture, out number);
    }

    /// <summary>
    /// Splits a number into the parts <see cref="NumberInfo"/> describes it by.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns>Returns the parts, from the sign to the precision.</returns>
    public static IReadOnlyList<NumberPart> GetParts(NumberInfo number) =>
    [
        new("Sign", number.Sign switch { < 0 => "−1 (negative)", 0 => "0 (zero)", _ => "+1 (positive)" }, "Whether the number is below, at or above zero."),
        new("Unscaled value", Write(number.UnscaledValue), "Every digit as a whole number, ignoring the decimal point, trailing zeros and all."),
        new("Scale", Write(number.Scale), "How many of those digits come after the decimal point."),
        new("Significand", Write(number.Significand), "The unscaled value with its trailing zeros removed."),
        new("Exponent", Write(number.Exponent), "The power of ten the significand is multiplied by."),
        new("Precision", Write(number.Precision), "How many significant digits the number has."),
        new("As significand × 10ⁿ", $"{Write(number.Significand)} × 10^{Write(number.Exponent)}", "The number rebuilt from its significand and exponent.")
    ];

    /// <summary>
    /// Finds what each .NET number type stores when it's given a number, written out in full.
    /// </summary>
    /// <param name="text">The number as typed, which each type parses itself, as code would.</param>
    /// <param name="number">The number, exactly.</param>
    /// <returns>Returns the stored value of <c>decimal</c>, <c>float</c>, <c>double</c>, <c>Float128</c> and <c>Float256</c>.</returns>
    public static IReadOnlyList<StoredValue> GetStoredValues(string text, NumberInfo number) =>
    [
        Store<decimal>(text, number, "decimal", "128-bit decimal, 28 to 29 digits", value => value.ToNumberInfo()),
        Store<float>(text, number, "float", "32-bit binary float", value => value.ToNumberInfo(ConversionMode.Binary)),
        Store<double>(text, number, "double", "64-bit binary float", value => value.ToNumberInfo(ConversionMode.Binary)),
        Store<Float128>(text, number, "Float128", "128-bit binary float", value => value.ToNumberInfo(ConversionMode.Binary)),
        Store<Float256>(text, number, "Float256", "256-bit binary float", value => value.ToNumberInfo(ConversionMode.Binary))
    ];

    /// <summary>
    /// Writes a number in each of the standard .NET numeric formats.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns>Returns each format's name, specifier and the number written in it, skipping any the number can't be written in.</returns>
    public static IReadOnlyList<(string Name, string Specifier, string Value)> GetFormats(NumberInfo number)
    {
        (string Name, string Specifier)[] formats =
            [("General", "G"), ("Fixed point", "F"), ("Number", "N"), ("Scientific", "E"), ("Percent", "P"), ("Round trip", "R"), ("Currency", "C")];

        List<(string Name, string Specifier, string Value)> written = [];

        foreach ((string name, string specifier) in formats)
        {
            try
            {
                written.Add((name, specifier, number.ToString(specifier, CultureInfo.InvariantCulture)));
            }
            catch (FormatException)
            {
                // Why: a format that doesn't apply to this number is left out rather than shown as an error.
            }
        }

        return written;
    }

    /// <summary>
    /// Finds what one number type stores when it parses the number.
    /// </summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="text">The number as typed.</param>
    /// <param name="number">The number, exactly.</param>
    /// <param name="typeName">The type's name.</param>
    /// <param name="description">What the type is.</param>
    /// <param name="describe">The conversion of a stored value to its exact <see cref="NumberInfo"/>.</param>
    /// <returns>Returns the stored value, or that the type can't hold the number.</returns>
    private static StoredValue Store<T>(string text, NumberInfo number, string typeName, string description, Func<T, NumberInfo> describe)
        where T : INumberBase<T>
    {
        if (!T.TryParse(text.Trim(), Styles, CultureInfo.InvariantCulture, out T? value) || !T.IsFinite(value))
            return new StoredValue { TypeName = typeName, Description = description, Value = "Out of range", IsExact = false, IsInRange = false };

        NumberInfo stored = describe(value);
        bool isExact = stored == number;
        BigDecimal error = ToBigDecimal(stored) - ToBigDecimal(number);

        return new StoredValue
        {
            TypeName = typeName,
            Description = description,
            Value = stored.ToString("R", CultureInfo.InvariantCulture),
            IsExact = isExact,
            IsInRange = true,
            Error = isExact ? null : NumberDisplay.FormatSignificant(error, ErrorDigits)
        };
    }

    /// <summary>
    /// Converts a number to a <see cref="BigDecimal"/>, which holds it exactly, to find a difference.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns>Returns the number as a <see cref="BigDecimal"/>.</returns>
    private static BigDecimal ToBigDecimal(NumberInfo number) => new(number.UnscaledValue, number.Scale);

    /// <summary>
    /// Writes a whole number with the invariant culture.
    /// </summary>
    /// <typeparam name="T">The integer type.</typeparam>
    /// <param name="value">The number.</param>
    /// <returns>Returns the number's digits, with a minus sign if it's negative.</returns>
    private static string Write<T>(T value) where T : IBinaryInteger<T> => value.ToString(null, CultureInfo.InvariantCulture);
}
