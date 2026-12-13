namespace OnixLabs.PowerTools.Tools.Sizes;

/// <summary>
/// Represents the range of a number type.
/// </summary>
/// <param name="TypeName">The type's name, such as <c>Int256</c>.</param>
/// <param name="Bits">The number of bits the type takes.</param>
/// <param name="Minimum">The smallest value, written out.</param>
/// <param name="Maximum">The largest value, written out.</param>
/// <param name="Note">Something worth knowing about the type, such as its precision or where it comes from.</param>
public sealed record TypeLimits(string TypeName, int Bits, string Minimum, string Maximum, string Note);
