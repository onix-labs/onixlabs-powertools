using Microsoft.AspNetCore.Components;
using OnixLabs.PowerTools.Tools.Guids;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the GUID generator: version 4 or 7 GUIDs, written in the format the person chooses.
/// </summary>
public sealed partial class GuidGeneratorPage : ComponentBase
{
    /// <summary>
    /// The GUIDs generated most recently.
    /// </summary>
    private IReadOnlyList<Guid> guids = [];

    /// <summary>
    /// How the GUIDs are written.
    /// </summary>
    private GuidFormat format = new();

    /// <summary>
    /// The version of GUID to generate: 4 or 7.
    /// </summary>
    private int version = 4;

    /// <summary>
    /// Gets or sets the number of GUIDs to generate.
    /// </summary>
    /// <value>A whole number from 1 to <see cref="GuidGenerator.MaximumCount"/>; values outside that are brought within it.</value>
    private int Count
    {
        get;
        set => field = int.Clamp(value, 1, GuidGenerator.MaximumCount);
    } = 1;

    /// <summary>
    /// Gets the format toggles, in the order the old site showed them.
    /// </summary>
    /// <value>Each toggle's name, whether it's on, and how to switch it.</value>
    private IEnumerable<(string Name, Func<bool> IsOn, Action Toggle)> FormatToggles =>
    [
        ("Hyphens", () => this.format.HasHyphens, () => this.format = this.format with { HasHyphens = !this.format.HasHyphens }),
        ("Braces", () => this.format.HasBraces, () => this.format = this.format with { HasBraces = !this.format.HasBraces }),
        ("Quotes", () => this.format.HasQuotes, () => this.format = this.format with { HasQuotes = !this.format.HasQuotes }),
        ("Commas", () => this.format.HasComma, () => this.format = this.format with { HasComma = !this.format.HasComma }),
        ("Uppercase", () => this.format.IsUppercase, () => this.format = this.format with { IsUppercase = !this.format.IsUppercase })
    ];

    /// <summary>
    /// Initializes the page with a GUID, so there's one to copy straight away.
    /// </summary>
    protected override void OnInitialized() => this.Generate();

    /// <summary>
    /// Generates GUIDs with the current settings.
    /// </summary>
    private void Generate() => this.guids = GuidGenerator.Generate(this.version, this.Count);
}
