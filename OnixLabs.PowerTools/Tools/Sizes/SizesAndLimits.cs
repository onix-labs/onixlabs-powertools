using System.Globalization;
using System.Numerics;
using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Calculator;

namespace OnixLabs.PowerTools.Tools.Sizes;

/// <summary>
/// Represents data size units and their conversion, the ranges of .NET's and the ONIXLabs number types, and powers of two.
/// </summary>
internal static class SizesAndLimits
{
    /// <summary>
    /// The number of decimal places a conversion is carried to.
    /// </summary>
    private const int ConversionPlaces = 30;

    /// <summary>
    /// The number of significant digits a floating-point limit is shown to.
    /// </summary>
    private const int LimitDigits = 20;

    /// <summary>
    /// Gets the decimal (SI) units of data size, including the ronna- and quetta- prefixes adopted in 2022.
    /// </summary>
    /// <value>The byte and its multiples by powers of 1,000.</value>
    public static IReadOnlyList<SizeUnit> DecimalUnits { get; } =
    [
        new("B", "byte", 1, "1"),
        new("kB", "kilobyte", BigInteger.Pow(10, 3), "10³"),
        new("MB", "megabyte", BigInteger.Pow(10, 6), "10⁶"),
        new("GB", "gigabyte", BigInteger.Pow(10, 9), "10⁹"),
        new("TB", "terabyte", BigInteger.Pow(10, 12), "10¹²"),
        new("PB", "petabyte", BigInteger.Pow(10, 15), "10¹⁵"),
        new("EB", "exabyte", BigInteger.Pow(10, 18), "10¹⁸"),
        new("ZB", "zettabyte", BigInteger.Pow(10, 21), "10²¹"),
        new("YB", "yottabyte", BigInteger.Pow(10, 24), "10²⁴"),
        new("RB", "ronnabyte", BigInteger.Pow(10, 27), "10²⁷"),
        new("QB", "quettabyte", BigInteger.Pow(10, 30), "10³⁰")
    ];

    /// <summary>
    /// Gets the binary (IEC) units of data size.
    /// </summary>
    /// <value>The multiples of the byte by powers of 1,024.</value>
    public static IReadOnlyList<SizeUnit> BinaryUnits { get; } =
    [
        new("KiB", "kibibyte", BigInteger.Pow(2, 10), "2¹⁰"),
        new("MiB", "mebibyte", BigInteger.Pow(2, 20), "2²⁰"),
        new("GiB", "gibibyte", BigInteger.Pow(2, 30), "2³⁰"),
        new("TiB", "tebibyte", BigInteger.Pow(2, 40), "2⁴⁰"),
        new("PiB", "pebibyte", BigInteger.Pow(2, 50), "2⁵⁰"),
        new("EiB", "exbibyte", BigInteger.Pow(2, 60), "2⁶⁰"),
        new("ZiB", "zebibyte", BigInteger.Pow(2, 70), "2⁷⁰"),
        new("YiB", "yobibyte", BigInteger.Pow(2, 80), "2⁸⁰")
    ];

    /// <summary>
    /// Gets every unit: the byte, then the decimal and binary units.
    /// </summary>
    /// <value>The units, in order of the lists they come from.</value>
    public static IReadOnlyList<SizeUnit> AllUnits { get; } = [.. DecimalUnits, .. BinaryUnits];

    /// <summary>
    /// Gets the ranges of the integer types: .NET's own, then the ONIXLabs 256- and 512-bit integers.
    /// </summary>
    /// <value>Each type's bits, minimum and maximum, written out in full.</value>
    public static IReadOnlyList<TypeLimits> IntegerLimits { get; } =
    [
        Describe<sbyte>("sbyte", "Signed."),
        Describe<byte>("byte", "Unsigned."),
        Describe<short>("short (Int16)", "Signed."),
        Describe<ushort>("ushort (UInt16)", "Unsigned."),
        Describe<int>("int (Int32)", "Signed."),
        Describe<uint>("uint (UInt32)", "Unsigned."),
        Describe<long>("long (Int64)", "Signed."),
        Describe<ulong>("ulong (UInt64)", "Unsigned."),
        Describe<Int128>("Int128", "Signed; .NET 7 and later."),
        Describe<UInt128>("UInt128", "Unsigned; .NET 7 and later."),
        Describe<Int256>("Int256", "Signed; OnixLabs.Numerics."),
        Describe<UInt256>("UInt256", "Unsigned; OnixLabs.Numerics."),
        Describe<Int512>("Int512", "Signed; OnixLabs.Numerics."),
        Describe<UInt512>("UInt512", "Unsigned; OnixLabs.Numerics.")
    ];

    /// <summary>
    /// Gets the ranges of the floating-point types: the largest value, and the smallest above zero, which for the IEEE 754 types is
    /// <c>Epsilon</c>, the smallest subnormal.
    /// </summary>
    /// <value>Each type's bits, smallest positive value, largest value and precision.</value>
    /// <remarks>
    /// Why: Float128's and Float256's extremes have thousands of digits, slow to write out in the browser, so they were computed once, exactly,
    /// by scripts outside the app; a unit test checks them against the library.
    /// </remarks>
    public static IReadOnlyList<TypeLimits> FloatLimits { get; } =
    [
        new("Half", 16, Significant((double)Half.Epsilon), Significant((double)Half.MaxValue), "About 3 significant digits."),
        new("float (Single)", 32, Significant(float.Epsilon), Significant(float.MaxValue), "About 7 significant digits."),
        new("double", 64, Significant(double.Epsilon), Significant(double.MaxValue), "About 15 to 17 significant digits."),
        new("decimal", 128, "1E-28", "79228162514264337593543950335", "28 to 29 significant digits, in decimal, so 0.1 is exact."),
        new("Float128", 128, Float128SmallestText, Float128MaximumText, "About 34 significant digits; OnixLabs.Numerics."),
        new("Float256", 256, Float256SmallestText, Float256MaximumText, "About 71 significant digits; OnixLabs.Numerics.")
    ];

    /// <summary>
    /// Gets Float128's smallest positive value, to 20 significant digits.
    /// </summary>
    /// <value>2 to the power −16,494.</value>
    internal static string Float128SmallestText => "6.4751751194380251109E-4966";

    /// <summary>
    /// Gets Float128's largest value, to 20 significant digits.
    /// </summary>
    /// <value>(2 − 2⁻¹¹²) × 2¹⁶³⁸³.</value>
    internal static string Float128MaximumText => "1.1897314953572317651E+4932";

    /// <summary>
    /// Gets Float256's smallest positive value, to 20 significant digits.
    /// </summary>
    /// <value>2 to the power −262,378.</value>
    internal static string Float256SmallestText => "2.248007086477036573E-78984";

    /// <summary>
    /// Gets Float256's largest value, to 20 significant digits.
    /// </summary>
    /// <value>(2 − 2⁻²³⁶) × 2²⁶²¹⁴³.</value>
    internal static string Float256MaximumText => "1.6113257174857604736E+78913";

    /// <summary>
    /// Gets the powers of two developers meet most, from 2⁰ to 2⁶⁴, then 2⁹⁶, 2¹²⁸, 2²⁵⁶ and 2⁵¹².
    /// </summary>
    /// <value>Each exponent and its power, written out with thousands separators.</value>
    public static IReadOnlyList<(int Exponent, string Value)> PowersOfTwo { get; } =
        [.. Enumerable.Range(0, 65).Concat([96, 128, 256, 512]).Select(exponent => (exponent, BigInteger.Pow(2, exponent).ToString("N0", CultureInfo.InvariantCulture)))];

    /// <summary>
    /// Converts a size to every unit.
    /// </summary>
    /// <param name="value">The size, in <paramref name="from"/>.</param>
    /// <param name="from">The unit the size is in.</param>
    /// <returns>Returns each unit with the size in it, to 30 decimal places, shown to 20 significant digits.</returns>
    public static IReadOnlyList<(SizeUnit Unit, string Value)> Convert(BigDecimal value, SizeUnit from)
    {
        BigDecimal bytes = value * new BigDecimal(from.Bytes);

        return
        [
            (new SizeUnit("bit", "bits", 1, "⅛ B"), NumberDisplay.FormatSignificant(bytes * 8, LimitDigits)),
            .. AllUnits.Select(unit => (unit, NumberDisplay.FormatSignificant(Divide(bytes, unit.Bytes), LimitDigits)))
        ];
    }

    /// <summary>
    /// Describes the range of an integer type.
    /// </summary>
    /// <typeparam name="T">The integer type.</typeparam>
    /// <param name="name">The type's name.</param>
    /// <param name="note">Something worth knowing about the type.</param>
    /// <returns>Returns the type's bits, minimum and maximum.</returns>
    private static TypeLimits Describe<T>(string name, string note) where T : IBinaryInteger<T>, IMinMaxValue<T> =>
        new(name, T.MaxValue.GetByteCount() * 8, T.MinValue.ToString("N0", CultureInfo.InvariantCulture), T.MaxValue.ToString("N0", CultureInfo.InvariantCulture), note);

    /// <summary>
    /// Writes a binary floating-point value exactly, to 20 significant digits.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>Returns the value, rounded half away from zero, in scientific notation when it's very large or small.</returns>
    private static string Significant(double value) => NumberDisplay.FormatSignificant(new BigDecimal(value, ConversionMode.Binary), LimitDigits);

    /// <summary>
    /// Divides a number of bytes by the size of a unit.
    /// </summary>
    /// <param name="bytes">The number of bytes.</param>
    /// <param name="unitBytes">The number of bytes in the unit.</param>
    /// <returns>Returns the quotient, to 30 decimal places.</returns>
    private static BigDecimal Divide(BigDecimal bytes, BigInteger unitBytes) =>
        BigDecimal.Divide(BigDecimal.SetScale(bytes, int.Max(bytes.Scale, ConversionPlaces)), new BigDecimal(unitBytes));
}
