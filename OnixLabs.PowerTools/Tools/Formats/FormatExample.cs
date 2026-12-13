namespace OnixLabs.PowerTools.Tools.Formats;

/// <summary>
/// Represents a .NET format string, with what it does.
/// </summary>
/// <param name="Format">The format string, such as <c>N2</c> or <c>yyyy-MM-dd</c>.</param>
/// <param name="Name">The format's name, such as <c>Number</c>.</param>
/// <param name="Description">What the format does, in plain words.</param>
public sealed record FormatExample(string Format, string Name, string Description);
