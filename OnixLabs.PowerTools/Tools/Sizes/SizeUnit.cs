using System.Numerics;

namespace OnixLabs.PowerTools.Tools.Sizes;

/// <summary>
/// Represents a unit of data size: a decimal (SI) multiple of the byte, such as kB, or a binary (IEC) one, such as KiB.
/// </summary>
/// <param name="Symbol">The unit's symbol, such as <c>MiB</c>.</param>
/// <param name="Name">The unit's name, such as <c>mebibyte</c>.</param>
/// <param name="Bytes">The number of bytes in one of the unit.</param>
/// <param name="Power">How the unit is reached, such as <c>10³</c> or <c>2²⁰</c>.</param>
internal sealed record SizeUnit(string Symbol, string Name, BigInteger Bytes, string Power);
