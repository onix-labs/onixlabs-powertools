using OnixLabs.PowerTools.Tools.Hmac;

namespace OnixLabs.PowerTools.UnitTests.Hmac;

/// <summary>
/// Verifies the HMAC generator against RFC 4231's test case 2 and against Python's hmac module for SHA-3, which .NET can't check in the browser.
/// </summary>
public sealed class HmacGeneratorTests
{
    /// <summary>
    /// The key of RFC 4231's test case 2.
    /// </summary>
    private static readonly byte[] Key = "Jefe"u8.ToArray();

    /// <summary>
    /// The message of RFC 4231's test case 2.
    /// </summary>
    private static readonly byte[] Message = "what do ya want for nothing?"u8.ToArray();

    /// <summary>
    /// Verifies each algorithm against a known HMAC of the same key and message.
    /// </summary>
    /// <param name="id">The identifier of the algorithm.</param>
    /// <param name="expected">The known HMAC.</param>
    [Theory]
    [InlineData("hmac-sha1", "effcdf6ae5eb2fa2d27416d5f184df9c259a7c79")]
    [InlineData("hmac-sha256", "5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3843")]
    [InlineData("hmac-sha512", "164b7a7bfcf819e2e395fbe73b56e0a387bd64222e831fd610270cd7ea2505549758bf75c05a994a6d034f65f8f0e6fdcaeab1a34d4a6b4b636e070a38bce737")]
    [InlineData("hmac-sha3-256", "c7d4072e788877ae3596bbb0da73b887c9171f93095b294ae857fbe2645e1ba5")]
    [InlineData("hmac-sha3-512", "5a4bfeab6166427c7a3647b747292b8384537cdb89afb3bf5665e4c5e709350b287baec921fd7ca0ee7a0c31d022a95e1fc92ba9d77df883960275beb4e62024")]
    public void Compute_KnownKeyAndMessage_ReturnsKnownHmac(string id, string expected)
    {
        byte[] mac = HmacGenerator.Compute(HmacGenerator.Find(id), Key, Message);

        Assert.Equal(expected, Convert.ToHexStringLower(mac));
    }

    /// <summary>
    /// Verifies that a key longer than the hash's block is hashed first, as RFC 2104 says.
    /// </summary>
    [Fact]
    public void Compute_KeyLongerThanBlock_HashesTheKeyFirst()
    {
        byte[] key = Enumerable.Repeat((byte)0xaa, 200).ToArray();
        byte[] message = System.Text.Encoding.UTF8.GetBytes("Test Using Larger Than Block-Size Key - Hash Key First");

        byte[] mac = HmacGenerator.Compute(HmacGenerator.Find("hmac-sha3-256"), key, message);

        Assert.Equal("49ad92b02124fdac9627ae45e008a696182ab6bfb8470457777c744aeb9df06f", Convert.ToHexStringLower(mac));
    }

    /// <summary>
    /// Verifies that authenticating a stream a piece at a time, as a file is, gives the same HMAC as authenticating it whole.
    /// </summary>
    /// <returns>Returns a task that completes once the HMACs are compared.</returns>
    [Fact]
    public async Task ComputeAsync_Stream_MatchesTheWholeHmac()
    {
        HmacAlgorithmOption algorithm = HmacGenerator.Find("hmac-sha3-384");
        byte[] message = System.Text.Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat("ONIXLabs ", 300_000)));
        using MemoryStream stream = new(message);

        byte[] streamed = await HmacGenerator.ComputeAsync(algorithm, Key, stream, new Progress<long>(), TestContext.Current.CancellationToken);

        Assert.Equal(HmacGenerator.Compute(algorithm, Key, message), streamed);
    }

    /// <summary>
    /// Verifies that keys are read in each format, and that invalid ones are refused.
    /// </summary>
    /// <param name="text">The key as typed.</param>
    /// <param name="formatId">The key's format.</param>
    /// <param name="expectedHex">The key's bytes in hexadecimal, or <see langword="null"/> if it should be refused.</param>
    [Theory]
    [InlineData("Jefe", "text", "4a656665")]
    [InlineData("4A 65 66 65", "hex", "4a656665")]
    [InlineData("SmVmZQ==", "base64", "4a656665")]
    [InlineData("xyz", "hex", null)]
    public void TryRead_Key_ReadsEachFormat(string text, string formatId, string? expectedHex)
    {
        bool isRead = KeyFormat.TryRead(text, formatId, out byte[] key);

        Assert.Equal(expectedHex is not null, isRead);

        if (expectedHex is not null)
            Assert.Equal(expectedHex, Convert.ToHexStringLower(key));
    }
}
