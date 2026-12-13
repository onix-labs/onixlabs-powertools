using OnixLabs.Security;

namespace OnixLabs.PowerTools.Tools.Tokens;

/// <summary>
/// Represents the generation of random tokens with the ONIXLabs <see cref="SecurityTokenBuilder"/>: from a cryptographically secure source,
/// or from a seeded pseudo-random one when the same tokens need making again.
/// </summary>
internal static class TokenGenerator
{
    /// <summary>
    /// The longest token that can be generated.
    /// </summary>
    public const int MaximumLength = 1024;

    /// <summary>
    /// The most tokens that can be generated at once.
    /// </summary>
    public const int MaximumCount = 100;

    /// <summary>
    /// Generates tokens drawn from the specified characters.
    /// </summary>
    /// <param name="length">The number of characters in each token, from 1 to <see cref="MaximumLength"/>.</param>
    /// <param name="count">The number of tokens to generate, from 1 to <see cref="MaximumCount"/>.</param>
    /// <param name="characters">The characters the tokens are drawn from; repeated characters are counted once.</param>
    /// <param name="seed">The seed of a pseudo-random source, which makes the same tokens every time; or <see langword="null"/> for a secure source.</param>
    /// <returns>Returns the tokens.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="length"/> or <paramref name="count"/> is out of range.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="characters"/> is empty.</exception>
    public static IReadOnlyList<string> Generate(int length, int count, string characters, int? seed = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, MaximumLength);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MaximumCount);
        ArgumentException.ThrowIfNullOrEmpty(characters);

        SecurityTokenBuilder builder = seed is int value
            ? SecurityTokenBuilder.CreatePseudoRandom(length, value)
            : SecurityTokenBuilder.CreateSecureRandom(length);

        builder.UseCharacters(characters);
        return [.. Enumerable.Range(0, count).Select(_ => builder.ToSecurityToken().ToString())];
    }

    /// <summary>
    /// Computes the strength of a token: the number of bits of randomness in it, log₂(alphabet size) for each character.
    /// </summary>
    /// <param name="length">The number of characters in the token.</param>
    /// <param name="characters">The characters the token is drawn from; repeated characters are counted once.</param>
    /// <returns>Returns the token's entropy in bits, or zero if there are no characters.</returns>
    public static double MeasureEntropy(int length, string characters)
    {
        int alphabetSize = characters.Distinct().Count();
        return alphabetSize is 0 ? 0 : length * Math.Log2(alphabetSize);
    }
}
