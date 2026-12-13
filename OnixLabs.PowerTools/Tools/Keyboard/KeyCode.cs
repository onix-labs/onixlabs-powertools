namespace OnixLabs.PowerTools.Tools.Keyboard;

/// <summary>
/// Represents a physical key, by the <c>code</c> a browser's keyboard events give it.
/// </summary>
/// <param name="Code">The key's <c>code</c>, which names its position, whatever the layout, such as <c>KeyA</c>.</param>
/// <param name="Key">The <c>key</c> it gives on a US layout without modifiers, such as <c>a</c>.</param>
/// <param name="Description">What the key is, in plain words.</param>
internal sealed record KeyCode(string Code, string Key, string Description);
