using Microsoft.AspNetCore.Components;
using OnixLabs.PowerTools.Tools.Colours;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the colour picker: one colour, set by the browser's picker, by its hue, saturation and lightness, or by its channels.
/// </summary>
public sealed partial class ColourPickerPage : ComponentBase
{
    /// <summary>
    /// The colour, as red, green and blue.
    /// </summary>
    private Colour colour = new(0xF7, 0x95, 0x33);

    /// <summary>
    /// The colour, as hue, saturation and lightness. Kept as set rather than recomputed from <see cref="colour"/> while it's being edited,
    /// so that a hue survives a saturation of zero.
    /// </summary>
    private HslColour hsl;

    /// <summary>
    /// Initializes the page with the brand's amber.
    /// </summary>
    protected override void OnInitialized() => this.SetRgb(this.colour);

    /// <summary>
    /// Sets the colour from the browser's picker.
    /// </summary>
    /// <param name="text">The colour's hex code.</param>
    private void SetHex(string? text)
    {
        if (Colour.TryParseHex(text ?? string.Empty, out Colour parsed))
            this.SetRgb(parsed);
    }

    /// <summary>
    /// Sets the colour from its red, green and blue channels.
    /// </summary>
    /// <param name="value">The colour.</param>
    private void SetRgb(Colour value)
    {
        this.colour = value;
        this.hsl = value.ToHsl();
    }

    /// <summary>
    /// Sets the colour from its hue, saturation and lightness.
    /// </summary>
    /// <param name="value">The hue, saturation and lightness.</param>
    private void SetHsl(HslColour value)
    {
        this.hsl = value;
        this.colour = Colour.FromHsl(value);
    }
}
