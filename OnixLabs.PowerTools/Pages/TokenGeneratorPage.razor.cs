using Microsoft.AspNetCore.Components;
using OnixLabs.PowerTools.Tools.Tokens;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the token generator: random tokens from chosen sets of characters, from a secure source or a seeded one.
/// </summary>
public sealed partial class TokenGeneratorPage : ComponentBase
{
    /// <summary>
    /// The identifiers of the character sets switched on.
    /// </summary>
    private readonly HashSet<string> selectedSets = ["upper", "lower", "digits"];

    /// <summary>
    /// The tokens generated most recently.
    /// </summary>
    private IReadOnlyList<string> tokens = [];

    /// <summary>
    /// The source tokens come from: <c>secure</c>, or <c>seeded</c> for a pseudo-random source that repeats for the same seed.
    /// </summary>
    private string source = "secure";

    /// <summary>
    /// The seed of the pseudo-random source.
    /// </summary>
    private int seed = Random.Shared.Next();

    /// <summary>
    /// Gets or sets the number of characters in each token.
    /// </summary>
    /// <value>A whole number from 1 to <see cref="TokenGenerator.MaximumLength"/>; values outside that are brought within it.</value>
    private int Length
    {
        get;
        set => field = int.Clamp(value, 1, TokenGenerator.MaximumLength);
    } = 32;

    /// <summary>
    /// Gets or sets the number of tokens to generate.
    /// </summary>
    /// <value>A whole number from 1 to <see cref="TokenGenerator.MaximumCount"/>; values outside that are brought within it.</value>
    private int Count
    {
        get;
        set => field = int.Clamp(value, 1, TokenGenerator.MaximumCount);
    } = 1;

    /// <summary>
    /// Gets a value indicating whether tokens come from a seeded pseudo-random source rather than a secure one.
    /// </summary>
    /// <value><see langword="true"/> for the seeded source; otherwise, <see langword="false"/>.</value>
    private bool IsSeeded => this.source is "seeded";

    /// <summary>
    /// Gets every character a token can contain.
    /// </summary>
    /// <value>The characters of the chosen sets.</value>
    private string Alphabet => string.Concat(TokenCharacterSet.All.Where(set => this.selectedSets.Contains(set.Id)).Select(set => set.Characters));

    /// <summary>
    /// Gets the strength of a token with the current settings.
    /// </summary>
    /// <value>The token's entropy in bits.</value>
    private double Entropy => TokenGenerator.MeasureEntropy(this.Length, this.Alphabet);

    /// <summary>
    /// Gets a name for the strength of a token with the current settings.
    /// </summary>
    /// <value>A rating from the commonly used thresholds of 64 and 128 bits; a seeded token is never secure, however long.</value>
    private string StrengthName => this.IsSeeded ? "Not secure" : this.Entropy switch
    {
        < 64 => "Weak",
        < 128 => "Strong",
        _ => "Very strong"
    };

    /// <summary>
    /// Gets the badge class for the strength of a token with the current settings.
    /// </summary>
    /// <value>The class of the badge's colour.</value>
    private string StrengthClass => this.IsSeeded ? "badge-danger" : this.Entropy switch
    {
        < 64 => "badge-danger",
        < 128 => "badge-info",
        _ => "badge-success"
    };

    /// <summary>
    /// Initializes the page with a token, so there's one to copy straight away.
    /// </summary>
    protected override void OnInitialized() => this.Generate();

    /// <summary>
    /// Switches a character set on or off.
    /// </summary>
    /// <param name="id">The identifier of the set.</param>
    private void ToggleSet(string id)
    {
        if (!this.selectedSets.Remove(id))
            this.selectedSets.Add(id);
    }

    /// <summary>
    /// Picks a new seed at random.
    /// </summary>
    private void RandomizeSeed() => this.seed = Random.Shared.Next();

    /// <summary>
    /// Generates tokens with the current settings.
    /// </summary>
    private void Generate()
    {
        string alphabet = this.Alphabet;

        if (alphabet.Length > 0)
            this.tokens = TokenGenerator.Generate(this.Length, this.Count, alphabet, this.IsSeeded ? this.seed : null);
    }
}
