using System.Text;
using Microsoft.AspNetCore.Components;
using OnixLabs.PowerTools.Tools.Encoding;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the base converter: text in one format, decoded to bytes and encoded in another, as it's typed.
/// </summary>
public sealed partial class BaseConverterPage : ComponentBase
{
    /// <summary>
    /// The input converted to the output format.
    /// </summary>
    private string outputText = string.Empty;

    /// <summary>
    /// What's wrong with the input, or <see langword="null"/> if nothing is.
    /// </summary>
    private string? error;

    /// <summary>
    /// Gets or sets the identifier of the format the input is in.
    /// </summary>
    /// <value>The identifier of one of <see cref="TextFormats.All"/>.</value>
    private string InputFormatId { get; set; } = TextFormats.PlainText.Id;

    /// <summary>
    /// Gets or sets the identifier of the format to convert to.
    /// </summary>
    /// <value>The identifier of one of <see cref="TextFormats.All"/>.</value>
    private string OutputFormatId { get; set; } = "base64";

    /// <summary>
    /// Gets or sets the text to convert.
    /// </summary>
    /// <value>The input, as typed or pasted.</value>
    private string InputText { get; set; } = string.Empty;

    /// <summary>
    /// Converts the input to the output format.
    /// </summary>
    private void Convert()
    {
        TextFormat input = TextFormats.Find(this.InputFormatId);
        TextFormat output = TextFormats.Find(this.OutputFormatId);
        this.error = null;

        byte[] bytes;

        try
        {
            bytes = input.Decode(this.InputText);
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException or InvalidOperationException)
        {
            this.Fail($"This isn't valid {input.Name}. Check the characters, and the padding if the format uses it.");
            return;
        }

        try
        {
            this.outputText = output.Encode(bytes);
        }
        catch (DecoderFallbackException)
        {
            this.Fail("These bytes aren't valid UTF-8 text. Choose a base encoding as the output instead.");
        }
    }

    /// <summary>
    /// Shows what's wrong with the input, and clears the output.
    /// </summary>
    /// <param name="message">What's wrong, in plain words.</param>
    private void Fail(string message)
    {
        this.error = message;
        this.outputText = string.Empty;
    }

    /// <summary>
    /// Swaps the input and output, and their formats, to convert back the other way.
    /// </summary>
    private void Swap()
    {
        if (this.error is not null)
            return;

        (this.InputFormatId, this.OutputFormatId) = (this.OutputFormatId, this.InputFormatId);
        this.InputText = this.outputText;
        this.Convert();
    }
}
