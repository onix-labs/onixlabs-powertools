using System.Globalization;
using Microsoft.AspNetCore.Components;
using OnixLabs.PowerTools.Tools.Unicode;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the Unicode lookup: text described a code point at a time, the escapes of a chosen character, and a browser of code points.
/// </summary>
public sealed partial class UnicodeLookupPage : ComponentBase
{
    /// <summary>
    /// The number of code points the browser shows at a time.
    /// </summary>
    private const int BrowsePage = 64;

    /// <summary>
    /// The names, or <see langword="null"/> while they're fetched.
    /// </summary>
    private UnicodeNames? names;

    /// <summary>
    /// Why the names couldn't be fetched, or <see langword="null"/> if they could.
    /// </summary>
    private string? loadError;

    /// <summary>
    /// The code points of the text, described.
    /// </summary>
    private IReadOnlyList<UnicodeCharacter> characters = [];

    /// <summary>
    /// The code points the browser shows, described.
    /// </summary>
    private IReadOnlyList<UnicodeCharacter> browsed = [];

    /// <summary>
    /// The character whose escapes are shown, or <see langword="null"/> if none is.
    /// </summary>
    private UnicodeCharacter? selected;

    /// <summary>
    /// The first code point the browser shows.
    /// </summary>
    private int start = 0x2190;

    /// <summary>
    /// A value indicating whether the browser's starting point, as typed, is a code point.
    /// </summary>
    private bool isStartValid = true;

    /// <summary>
    /// Gets or sets the text to look up.
    /// </summary>
    /// <value>The text, starting with a mix of scripts, symbols and an emoji.</value>
    private string Text { get; set; } = "Héllo, 世界 → €5 👋🏽";

    /// <summary>
    /// Gets the browser's starting point in hexadecimal.
    /// </summary>
    /// <value>The code point, at least four digits.</value>
    private string StartText => this.start.ToString("X4", CultureInfo.InvariantCulture);

    /// <summary>
    /// Fetches the names, then describes the text and the browser's first code points.
    /// </summary>
    /// <returns>Returns a task that completes once the names have been fetched, or failed to be.</returns>
    protected override async Task OnInitializedAsync()
    {
        try
        {
            this.names = await UnicodeLookup.LoadAsync(this.Http);
            this.Describe();
            this.Browse();
        }
        catch (HttpRequestException exception)
        {
            this.loadError = $"The character names couldn't be loaded ({exception.Message}). Reload the page to try again.";
        }
    }

    /// <summary>
    /// Describes the text as it stands, keeping the selection on the first character.
    /// </summary>
    private void Describe()
    {
        if (this.names is null)
            return;

        this.characters = UnicodeLookup.DescribeText(this.Text, this.names);
        this.selected = this.characters.Count > 0 ? this.characters[0] : this.selected;
    }

    /// <summary>
    /// Describes the browser's code points.
    /// </summary>
    private void Browse()
    {
        if (this.names is not null)
            this.browsed = UnicodeLookup.DescribeRange(this.start, BrowsePage, this.names);
    }

    /// <summary>
    /// Shows a character's escapes.
    /// </summary>
    /// <param name="character">The character.</param>
    private void Select(UnicodeCharacter character) => this.selected = character;

    /// <summary>
    /// Moves the browser a page back or forward.
    /// </summary>
    /// <param name="direction">-1 to move back; 1 to move forward.</param>
    private void Page(int direction)
    {
        this.start = int.Clamp(this.start + (direction * BrowsePage), 0, UnicodeLookup.MaximumCodePoint - BrowsePage + 1);
        this.isStartValid = true;
        this.Browse();
    }

    /// <summary>
    /// Moves the browser to a code point typed in hexadecimal.
    /// </summary>
    /// <param name="change">The change event, carrying the text.</param>
    private void SetStart(ChangeEventArgs change)
    {
        string text = (change.Value as string ?? string.Empty).Trim().TrimStart('U', 'u', '+');
        this.isStartValid = int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int codePoint) && codePoint is >= 0 and <= UnicodeLookup.MaximumCodePoint;

        if (!this.isStartValid)
            return;

        this.start = codePoint;
        this.Browse();
    }
}
