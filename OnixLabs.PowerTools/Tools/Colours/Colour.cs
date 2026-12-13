using System.Globalization;

namespace OnixLabs.PowerTools.Tools.Colours;

/// <summary>
/// Represents a colour as CSS writes it: red, green and blue channels from 0 to 255, with conversion to and from hue, saturation and lightness.
/// </summary>
/// <param name="Red">The red channel, from 0 to 255.</param>
/// <param name="Green">The green channel, from 0 to 255.</param>
/// <param name="Blue">The blue channel, from 0 to 255.</param>
internal readonly record struct Colour(int Red, int Green, int Blue)
{
    /// <summary>
    /// Gets the colour in CSS hexadecimal notation.
    /// </summary>
    /// <value>The colour, such as <c>#F79533</c>.</value>
    public string Hex => $"#{this.Red:X2}{this.Green:X2}{this.Blue:X2}";

    /// <summary>
    /// Gets the colour in CSS <c>rgb()</c> notation.
    /// </summary>
    /// <value>The colour, such as <c>rgb(247, 149, 51)</c>.</value>
    public string Rgb => $"rgb({this.Red}, {this.Green}, {this.Blue})";

    /// <summary>
    /// Gets a value indicating whether the colour is light enough that black text on it reads better than white.
    /// </summary>
    /// <value><see langword="true"/> when the colour's relative luminance (WCAG 2) is above 0.179, where black and white contrast with it equally.</value>
    public bool IsLight => (0.2126 * Linearize(this.Red)) + (0.7152 * Linearize(this.Green)) + (0.0722 * Linearize(this.Blue)) > 0.179;

    /// <summary>
    /// Reads a colour in CSS hexadecimal notation, with or without the hash.
    /// </summary>
    /// <param name="text">The colour, such as <c>#F79533</c> or <c>f79533</c>.</param>
    /// <param name="colour">When this method returns, contains the colour, or black if the text isn't one.</param>
    /// <returns>Returns <see langword="true"/> if the text is a six-digit hexadecimal colour; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseHex(string text, out Colour colour)
    {
        string digits = text.Trim().TrimStart('#');

        if (digits.Length is 6 && int.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int value))
        {
            colour = new Colour((value >> 16) & 0xFF, (value >> 8) & 0xFF, value & 0xFF);
            return true;
        }

        colour = default;
        return false;
    }

    /// <summary>
    /// Creates a colour from its hue, saturation and lightness.
    /// </summary>
    /// <param name="hsl">The hue, saturation and lightness.</param>
    /// <returns>Returns the colour, with each channel rounded to the nearest whole number.</returns>
    public static Colour FromHsl(HslColour hsl)
    {
        double saturation = hsl.Saturation / 100.0;
        double lightness = hsl.Lightness / 100.0;
        double chroma = (1 - Math.Abs((2 * lightness) - 1)) * saturation;
        double sector = (hsl.Hue % 360) / 60.0;
        double second = chroma * (1 - Math.Abs((sector % 2) - 1));
        double match = lightness - (chroma / 2);

        (double red, double green, double blue) = (int)sector switch
        {
            0 => (chroma, second, 0.0),
            1 => (second, chroma, 0.0),
            2 => (0.0, chroma, second),
            3 => (0.0, second, chroma),
            4 => (second, 0.0, chroma),
            _ => (chroma, 0.0, second)
        };

        return new Colour(ToChannel(red + match), ToChannel(green + match), ToChannel(blue + match));
    }

    /// <summary>
    /// Computes the colour's hue, saturation and lightness.
    /// </summary>
    /// <returns>Returns the hue in degrees and the saturation and lightness in percent, each rounded to the nearest whole number.</returns>
    public HslColour ToHsl()
    {
        double red = this.Red / 255.0;
        double green = this.Green / 255.0;
        double blue = this.Blue / 255.0;
        double maximum = Math.Max(red, Math.Max(green, blue));
        double minimum = Math.Min(red, Math.Min(green, blue));
        double lightness = (maximum + minimum) / 2;

        // Why: comparing the channels' whole-number values is exact; the doubles they divide into are not.
        if (this.Red == this.Green && this.Green == this.Blue)
            return new HslColour(0, 0, (int)Math.Round(lightness * 100));

        double range = maximum - minimum;
        double saturation = lightness > 0.5 ? range / (2 - maximum - minimum) : range / (maximum + minimum);
        int largest = Math.Max(this.Red, Math.Max(this.Green, this.Blue));

        double hue = largest == this.Red ? ((green - blue) / range) + (green < blue ? 6 : 0)
            : largest == this.Green ? ((blue - red) / range) + 2
            : ((red - green) / range) + 4;

        return new HslColour((int)Math.Round(hue * 60) % 360, (int)Math.Round(saturation * 100), (int)Math.Round(lightness * 100));
    }

    /// <summary>
    /// Converts a channel from the range 0 to 1 to the range 0 to 255.
    /// </summary>
    /// <param name="value">The channel, from 0 to 1.</param>
    /// <returns>Returns the channel, rounded to the nearest whole number and kept within 0 to 255.</returns>
    private static int ToChannel(double value) => int.Clamp((int)Math.Round(value * 255), 0, 255);

    /// <summary>
    /// Converts an sRGB channel to linear light, as WCAG's relative luminance needs.
    /// </summary>
    /// <param name="channel">The channel, from 0 to 255.</param>
    /// <returns>Returns the channel's linear intensity, from 0 to 1.</returns>
    private static double Linearize(int channel)
    {
        double value = channel / 255.0;
        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }
}
