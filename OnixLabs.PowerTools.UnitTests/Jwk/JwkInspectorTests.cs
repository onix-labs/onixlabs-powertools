using OnixLabs.PowerTools.Tools.Jwk;

namespace OnixLabs.PowerTools.UnitTests.Jwk;

/// <summary>
/// Verifies the JWK inspector against RFC 8037's Ed25519 example.
/// </summary>
public sealed class JwkInspectorTests
{
    /// <summary>
    /// The RFC 7638 thumbprint of RFC 8037's example key, from RFC 8037, appendix A.3.
    /// </summary>
    private const string ExampleThumbprint = "kPrK_qmxVWaYVA9wwBF6Iuo3vVzz7TxHCTwXBygrS4k";

    /// <summary>
    /// Verifies the example key's thumbprint, description and PEM.
    /// </summary>
    [Fact]
    public void TryInspect_Example_ReturnsTheRfcThumbprint()
    {
        Assert.True(JwkInspector.TryInspect(JwkInspector.Example, out JwkInspection? inspection, out _));

        Assert.Equal(ExampleThumbprint, inspection?.ThumbprintBase64Url);
        Assert.Equal("OKP · Ed25519", inspection?.Description);
        Assert.StartsWith("-----BEGIN PUBLIC KEY-----", inspection?.Pem, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that a key's PEM, inspected in turn, is the same key.
    /// </summary>
    [Fact]
    public void TryInspect_PemOfAKey_IsTheSameKey()
    {
        Assert.True(JwkInspector.TryInspect(JwkInspector.Example, out JwkInspection? fromJson, out _));

        Assert.True(JwkInspector.TryInspect(fromJson?.Pem ?? string.Empty, out JwkInspection? fromPem, out _));

        Assert.Equal(ExampleThumbprint, fromPem?.ThumbprintBase64Url);
    }

    /// <summary>
    /// Verifies that a key's private part is removed before it's read, and said so, leaving the thumbprint unchanged.
    /// </summary>
    [Fact]
    public void TryInspect_KeyWithPrivatePart_RemovesIt()
    {
        const string privateKey = "{\"kty\":\"OKP\",\"crv\":\"Ed25519\",\"d\":\"nWGxne_9WmC6hEr0kuwsxERJxWl7MmkZcDusAxyuf2A\","
            + "\"x\":\"11qYAYKxCrfVS_7TyWQHOg7hcvPapiMlrwIaaPcHURo\"}";

        Assert.True(JwkInspector.TryInspect(privateKey, out JwkInspection? inspection, out _));

        Assert.True(inspection?.HadPrivateMembers);
        Assert.DoesNotContain(inspection?.Members ?? [], member => member.Name is "d");
        Assert.DoesNotContain("\"d\"", inspection?.PublicJson, StringComparison.Ordinal);
        Assert.Equal(ExampleThumbprint, inspection?.ThumbprintBase64Url);
    }

    /// <summary>
    /// Verifies that the first key of a key set is inspected.
    /// </summary>
    [Fact]
    public void TryInspect_KeySet_InspectsItsFirstKey()
    {
        string set = $"{{\"keys\":[{JwkInspector.Example},{JwkInspector.Example}]}}";

        Assert.True(JwkInspector.TryInspect(set, out JwkInspection? inspection, out _));

        Assert.Equal(ExampleThumbprint, inspection?.ThumbprintBase64Url);
        Assert.NotNull(inspection?.Note);
    }

    /// <summary>
    /// Verifies that private PEM keys, invalid JSON and empty input are refused with a reason.
    /// </summary>
    /// <param name="input">The input.</param>
    [Theory]
    [InlineData("-----BEGIN PRIVATE KEY-----\nMC4CAQAwBQYDK2VwBCIEIJ1hsZ3v/VpguoRK9JLsLMRESe1pezJpGXA7rAMcrn9g\n-----END PRIVATE KEY-----")]
    [InlineData("{ not json")]
    [InlineData("   ")]
    public void TryInspect_Unreadable_ReturnsAReason(string input)
    {
        bool isRead = JwkInspector.TryInspect(input, out _, out string? error);

        Assert.False(isRead);
        Assert.False(string.IsNullOrEmpty(error));
    }
}
