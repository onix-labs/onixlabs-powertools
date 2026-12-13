using System.Globalization;

namespace OnixLabs.PowerTools.Tools.Formats;

/// <summary>
/// Represents .NET's numeric and date and time format strings, applied by .NET itself in the invariant culture.
/// </summary>
/// <remarks>
/// Why the invariant culture alone: the site is built without culture data (InvariantGlobalization), which keeps its download small.
/// </remarks>
internal static class FormatStrings
{
    /// <summary>
    /// The numeric formats that apply only to whole numbers.
    /// </summary>
    private static readonly HashSet<char> IntegerOnly = ['D', 'X', 'B'];

    /// <summary>
    /// Gets the standard numeric format strings, each with a precision where one is typical.
    /// </summary>
    /// <value>One example of each standard numeric format specifier.</value>
    public static IReadOnlyList<FormatExample> StandardNumeric { get; } =
    [
        new("C2", "Currency", "A currency amount, here to 2 decimal places. The invariant culture's currency sign is ¤."),
        new("D8", "Decimal", "A whole number, padded with zeros to 8 digits; a fraction is dropped."),
        new("E3", "Exponential", "Scientific notation, with 3 digits after the point."),
        new("F2", "Fixed-point", "Fixed to 2 decimal places, without thousands separators."),
        new("G", "General", "The more compact of fixed-point and scientific."),
        new("N2", "Number", "Thousands separators and 2 decimal places."),
        new("P1", "Percent", "Multiplied by 100, with a percent sign, to 1 decimal place."),
        new("R", "Round-trip", "The shortest text that parses back to the same double."),
        new("X8", "Hexadecimal", "A whole number in hexadecimal, padded to 8 digits; x8 is lower case. A fraction is dropped."),
        new("B16", "Binary", "A whole number in binary, padded to 16 digits; .NET 8 and later. A fraction is dropped.")
    ];

    /// <summary>
    /// Gets examples of custom numeric format strings.
    /// </summary>
    /// <value>Examples of the custom numeric format specifiers.</value>
    public static IReadOnlyList<FormatExample> CustomNumeric { get; } =
    [
        new("0000.00", "Zero placeholders", "Each 0 is a digit, shown even when it's zero."),
        new("#,##0.##", "Digit placeholders", "Each # is a digit, shown only when it matters; the comma groups thousands."),
        new("0.###E+0", "Exponent", "Scientific notation with an explicit sign on the exponent."),
        new("#,##0,,'M'", "Scaling", "A comma just before the point divides by 1,000 for each comma; here, millions."),
        new("0.0%", "Percent", "Multiplied by 100, with a percent sign."),
        new("0.0‰", "Per mille", "Multiplied by 1,000, with a per mille sign."),
        new("+0.00;-0.00;'zero'", "Sections", "Separate formats for positive, negative and zero values, split by semicolons.")
    ];

    /// <summary>
    /// Gets the standard date and time format strings.
    /// </summary>
    /// <value>Each standard date and time format specifier.</value>
    public static IReadOnlyList<FormatExample> StandardDateTime { get; } =
    [
        new("d", "Short date", "The date, briefly."),
        new("D", "Long date", "The date, in full."),
        new("f", "Full, short time", "The long date and short time."),
        new("F", "Full, long time", "The long date and long time."),
        new("g", "General, short time", "The short date and short time."),
        new("G", "General, long time", "The short date and long time."),
        new("M", "Month and day", "The month and day; m is the same."),
        new("O", "Round-trip", "ISO 8601 with fractional seconds and offset, which parses back exactly; o is the same."),
        new("R", "RFC 1123", "The HTTP date format, in UTC; r is the same."),
        new("s", "Sortable", "ISO 8601 to the second, without an offset."),
        new("t", "Short time", "The time, briefly."),
        new("T", "Long time", "The time, with seconds."),
        new("u", "Universal sortable", "Sortable, in UTC, ending in Z."),
        new("U", "Universal full", "The full date and time, converted to UTC."),
        new("Y", "Year and month", "The year and month; y is the same.")
    ];

    /// <summary>
    /// Gets examples of custom date and time format strings.
    /// </summary>
    /// <value>Examples of the custom date and time format specifiers.</value>
    public static IReadOnlyList<FormatExample> CustomDateTime { get; } =
    [
        new("yyyy-MM-dd", "ISO date", "yyyy is the four-digit year, MM the month, dd the day. mm would be minutes."),
        new("dd/MM/yyyy", "UK date", "Slashes are replaced by the culture's date separator."),
        new("HH:mm:ss.fff", "24-hour time", "HH is the hour from 00 to 23, fff the milliseconds."),
        new("h:mm tt", "12-hour time", "h is the hour from 1 to 12, tt the AM or PM designator."),
        new("dddd, d MMMM yyyy", "Long names", "dddd is the day's name, MMMM the month's; ddd and MMM abbreviate them."),
        new("yyyy-MM-ddTHH:mm:sszzz", "With offset", "zzz is the offset from UTC, such as +01:00."),
        new("'Week of' d MMM", "Literal text", "Text in single quotes is copied as it is.")
    ];

    /// <summary>
    /// Applies a numeric format to a number.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <param name="format">The format string.</param>
    /// <returns>Returns the formatted number, or why it couldn't be formatted, in angle brackets.</returns>
    public static string FormatNumber(decimal number, string format)
    {
        try
        {
            char specifier = format.Length > 0 ? char.ToUpperInvariant(format[0]) : ' ';
            bool isStandard = format.Length > 0 && char.IsLetter(format[0]) && format[1..].All(char.IsAsciiDigit);

            if (isStandard && IntegerOnly.Contains(specifier))
                return FormatWholePart(number, format);

            // Why: decimal has no round-trip format; it's defined for the binary floating-point types, so it's shown for the number as a double.
            return isStandard && specifier is 'R'
                ? ((double)number).ToString(format, CultureInfo.InvariantCulture)
                : number.ToString(format, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            return "<not a valid numeric format>";
        }
    }

    /// <summary>
    /// Applies a format for whole numbers only to a number's whole part, saying so when the number has a fractional part.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <param name="format">The format string, such as <c>X8</c>.</param>
    /// <returns>Returns the formatted whole part, followed by which whole number it is if the number had a fraction.</returns>
    private static string FormatWholePart(decimal number, string format)
    {
        decimal whole = decimal.Truncate(number);

        if (whole is < long.MinValue or > long.MaxValue)
            return "<too large for a whole-number format>";

        string formatted = ((long)whole).ToString(format, CultureInfo.InvariantCulture);
        return whole == number ? formatted : $"{formatted} (of the whole part, {whole.ToString(CultureInfo.InvariantCulture)})";
    }

    /// <summary>
    /// Applies a date and time format to a moment.
    /// </summary>
    /// <param name="moment">The moment, with its offset from UTC.</param>
    /// <param name="format">The format string.</param>
    /// <returns>Returns the formatted moment, or why it couldn't be formatted, in angle brackets.</returns>
    public static string FormatDateTime(DateTimeOffset moment, string format)
    {
        try
        {
            // Why: DateTimeOffset has no U format, which converts a DateTime to UTC; the moment's UTC DateTime gives the same result.
            return format is "U" ? moment.UtcDateTime.ToString(format, CultureInfo.InvariantCulture) : moment.ToString(format, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            return "<not a valid date and time format>";
        }
    }
}
