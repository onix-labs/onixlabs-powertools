using OnixLabs.PowerTools.Tools.Encoding;

namespace OnixLabs.PowerTools.UnitTests.Encoding;

/// <summary>
/// Verifies the base converter's formats.
/// </summary>
public sealed class TextFormatsTests
{
    /// <summary>
    /// Gets the identifier of every format, as test data.
    /// </summary>
    /// <value>Each format's identifier.</value>
    public static TheoryData<string> FormatIds => [.. TextFormats.All.Select(format => format.Id)];

    /// <summary>
    /// Verifies that every format decodes what it encodes, byte for byte.
    /// </summary>
    /// <param name="id">The identifier of the format.</param>
    [Theory]
    [MemberData(nameof(FormatIds))]
    public void Decode_EncodedText_ReturnsOriginalBytes(string id)
    {
        TextFormat format = TextFormats.Find(id);
        byte[] bytes = "Hello, ONIXLabs! 👋"u8.ToArray();

        byte[] decoded = format.Decode(format.Encode(bytes));

        Assert.Equal(bytes, decoded);
    }

    /// <summary>
    /// Verifies well-known encodings of a short string.
    /// </summary>
    /// <param name="id">The identifier of the format.</param>
    /// <param name="expected">The expected encoding of "foobar".</param>
    [Theory]
    [InlineData("base16-lower", "666f6f626172")]
    [InlineData("base16-upper", "666F6F626172")]
    [InlineData("base32-padded", "MZXW6YTBOI======")]
    [InlineData("base64", "Zm9vYmFy")]
    public void Encode_KnownText_ReturnsStandardEncoding(string id, string expected)
    {
        string encoded = TextFormats.Find(id).Encode("foobar"u8.ToArray());

        Assert.Equal(expected, encoded);
    }

    /// <summary>
    /// Verifies that white space, as in wrapped Base64, is ignored when decoding.
    /// </summary>
    [Fact]
    public void Decode_TextWithLineBreaks_IgnoresThem()
    {
        byte[] decoded = TextFormats.Find("base64").Decode("Zm9v\nYmFy");

        Assert.Equal("foobar"u8.ToArray(), decoded);
    }
}
