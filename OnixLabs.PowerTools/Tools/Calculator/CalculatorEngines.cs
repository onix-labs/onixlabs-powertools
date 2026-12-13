using OnixLabs.Numerics;

namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents the number types the calculator offers.
/// </summary>
internal static class CalculatorEngines
{
    /// <summary>
    /// The number of decimal places BigDecimal carries division to unless the person chooses otherwise.
    /// </summary>
    public const int DefaultDecimalPlaces = 50;

    /// <summary>
    /// Creates the calculators, one for each number type, in the order they're offered.
    /// </summary>
    /// <param name="decimalPlaces">The number of decimal places that BigDecimal carries division and roots to.</param>
    /// <returns>Returns the calculators.</returns>
    public static IReadOnlyList<ICalculatorEngine> Create(int decimalPlaces) =>
    [
        new DecimalNumberSystem(decimalPlaces),
        new FloatNumberSystem<Float256>(
            "Float256",
            "A 256-bit binary float, good to about 70 significant digits, with trigonometry, logarithms and roots. Like any binary float, "
            + "it holds most decimals only approximately.",
            70,
            value => new BigDecimal(value)),
        new FloatNumberSystem<Float128>(
            "Float128",
            "IEEE 754 quadruple precision: a 128-bit binary float, good to about 33 significant digits, with the same scientific functions as Float256.",
            33,
            value => new BigDecimal(value))
    ];
}
