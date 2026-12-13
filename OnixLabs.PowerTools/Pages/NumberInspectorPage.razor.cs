using Microsoft.AspNetCore.Components;
using OnixLabs.Numerics;
using OnixLabs.PowerTools.Tools.Numbers;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the number inspector: a number split into its parts as it's typed, with what each .NET number type stores for it.
/// </summary>
public sealed partial class NumberInspectorPage : ComponentBase
{
    /// <summary>
    /// The number's parts.
    /// </summary>
    private IReadOnlyList<NumberPart> parts = [];

    /// <summary>
    /// What each number type stores for the number.
    /// </summary>
    private IReadOnlyList<StoredValue> storedValues = [];

    /// <summary>
    /// The number written in each standard format.
    /// </summary>
    private IReadOnlyList<(string Name, string Specifier, string Value)> formats = [];

    /// <summary>
    /// A value indicating whether the text is a number.
    /// </summary>
    private bool isValid = true;

    /// <summary>
    /// Gets or sets the number as typed.
    /// </summary>
    /// <value>The text, starting at 0.1, the classic number binary floats can't hold.</value>
    private string Text { get; set; } = "0.1";

    /// <summary>
    /// Inspects the starting number, so the page opens with an example.
    /// </summary>
    protected override void OnInitialized() => this.Inspect();

    /// <summary>
    /// Inspects the number as typed.
    /// </summary>
    private void Inspect()
    {
        this.isValid = NumberAnatomy.TryParse(this.Text, out NumberInfo number);

        if (!this.isValid)
            return;

        this.parts = NumberAnatomy.GetParts(number);
        this.storedValues = NumberAnatomy.GetStoredValues(this.Text, number);
        this.formats = NumberAnatomy.GetFormats(number);
    }
}
