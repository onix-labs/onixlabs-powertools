namespace OnixLabs.PowerTools.Tools.Colours;

/// <summary>
/// Represents a colour by its hue, saturation and lightness, as CSS's <c>hsl()</c> writes it.
/// </summary>
/// <param name="Hue">The hue in degrees, from 0 to 359.</param>
/// <param name="Saturation">The saturation in percent, from 0 to 100.</param>
/// <param name="Lightness">The lightness in percent, from 0 to 100.</param>
internal readonly record struct HslColour(int Hue, int Saturation, int Lightness)
{
    /// <summary>
    /// Gets the colour in CSS <c>hsl()</c> notation.
    /// </summary>
    /// <value>The colour, such as <c>hsl(30, 92%, 58%)</c>.</value>
    public string Css => $"hsl({this.Hue}, {this.Saturation}%, {this.Lightness}%)";
}
