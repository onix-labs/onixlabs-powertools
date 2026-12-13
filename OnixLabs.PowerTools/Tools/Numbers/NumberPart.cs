namespace OnixLabs.PowerTools.Tools.Numbers;

/// <summary>
/// Represents one part of a number, as <c>NumberInfo</c> splits it.
/// </summary>
/// <param name="Name">The part's name, such as <c>Scale</c>.</param>
/// <param name="Value">The part's value for the number, such as <c>4</c>.</param>
/// <param name="Explanation">What the part means, in plain words.</param>
internal sealed record NumberPart(string Name, string Value, string Explanation);
