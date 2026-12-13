using OnixLabs.PowerTools.Tools.Tokens;

namespace OnixLabs.PowerTools.UnitTests.Tokens;

/// <summary>
/// Verifies the token generator.
/// </summary>
public sealed class TokenGeneratorTests
{
    /// <summary>
    /// Verifies that tokens have the requested length and use only the allowed characters.
    /// </summary>
    [Fact]
    public void Generate_Settings_ReturnsTokensOfTheAllowedCharacters()
    {
        IReadOnlyList<string> tokens = TokenGenerator.Generate(40, 5, "abc123");

        Assert.Equal(5, tokens.Count);
        Assert.All(tokens, token => Assert.Equal(40, token.Length));
        Assert.All(tokens, token => Assert.True(token.All("abc123".Contains)));
    }

    /// <summary>
    /// Verifies that a token's strength counts each distinct character once.
    /// </summary>
    [Fact]
    public void MeasureEntropy_RepeatedCharacters_CountsEachOnce()
    {
        double entropy = TokenGenerator.MeasureEntropy(10, "aabbccdd");

        Assert.Equal(20, entropy, 6);
    }

    /// <summary>
    /// Verifies that a seeded source makes the same tokens every time, as the old site's pseudo-random option did.
    /// </summary>
    [Fact]
    public void Generate_SameSeed_MakesTheSameTokens()
    {
        IReadOnlyList<string> first = TokenGenerator.Generate(24, 3, "abcdef0123456789", seed: 42);
        IReadOnlyList<string> second = TokenGenerator.Generate(24, 3, "abcdef0123456789", seed: 42);

        Assert.Equal(first, second);
    }

    /// <summary>
    /// Verifies that settings out of range are refused.
    /// </summary>
    [Fact]
    public void Generate_ZeroLength_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => TokenGenerator.Generate(0, 1, "abc"));
}
