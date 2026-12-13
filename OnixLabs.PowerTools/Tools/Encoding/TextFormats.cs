using System.Text;
using OnixLabs.Core.Text;

namespace OnixLabs.PowerTools.Tools.Encoding;

/// <summary>
/// Represents the text formats the base converter offers, built on the ONIXLabs base codecs.
/// </summary>
internal static class TextFormats
{
    /// <summary>
    /// The UTF-8 encoding, set to refuse bytes that aren't valid text rather than replace them silently.
    /// </summary>
    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <summary>
    /// Gets the plain-text format, which is selected first.
    /// </summary>
    /// <value>Plain text, encoded as UTF-8.</value>
    public static TextFormat PlainText { get; } = new()
    {
        Id = "text",
        Family = "Text",
        Name = "Plain text (UTF-8)",
        Decode = StrictUtf8.GetBytes,
        Encode = StrictUtf8.GetString
    };

    /// <summary>
    /// Gets every format, in the order they're listed.
    /// </summary>
    /// <value>Plain text, then each base encoding by family.</value>
    public static IReadOnlyList<TextFormat> All { get; } =
    [
        PlainText,
        Base16("base16-lower", "Base16 (lowercase)", Base16FormatProvider.Lowercase),
        Base16("base16-upper", "Base16 (uppercase)", Base16FormatProvider.Uppercase),
        Base32("base32", "Base32 (RFC 4648)", Base32FormatProvider.Rfc4648),
        Base32("base32-padded", "Base32 (RFC 4648, padded)", Base32FormatProvider.PaddedRfc4648),
        Base32("base32-hex", "Base32 (extended hex)", Base32FormatProvider.ExtendedHex),
        Base32("base32-hex-padded", "Base32 (extended hex, padded)", Base32FormatProvider.PaddedExtendedHex),
        Base32("base32-crockford", "Base32 (Crockford)", Base32FormatProvider.Crockford),
        Base32("base32-crockford-padded", "Base32 (Crockford, padded)", Base32FormatProvider.PaddedCrockford),
        Base32("base32-z", "Base32 (z-base-32)", Base32FormatProvider.ZBase32),
        Base32("base32-z-padded", "Base32 (z-base-32, padded)", Base32FormatProvider.PaddedZBase32),
        Base32("base32-geohash", "Base32 (Geohash)", Base32FormatProvider.GeoHash),
        Base32("base32-geohash-padded", "Base32 (Geohash, padded)", Base32FormatProvider.PaddedGeoHash),
        Base58("base58-bitcoin", "Base58 (Bitcoin)", Base58FormatProvider.Bitcoin),
        Base58("base58-flickr", "Base58 (Flickr)", Base58FormatProvider.Flickr),
        Base58("base58-ripple", "Base58 (Ripple)", Base58FormatProvider.Ripple),
        Base64("base64", "Base64 (RFC 4648)", Base64FormatProvider.Rfc4648),
        Base64("base64-url", "Base64 (URL-safe)", Base64FormatProvider.Url)
    ];

    /// <summary>
    /// Finds the format with the specified identifier.
    /// </summary>
    /// <param name="id">The format's identifier.</param>
    /// <returns>Returns the format, or plain text if no format has the identifier.</returns>
    public static TextFormat Find(string id) => All.FirstOrDefault(format => format.Id == id) ?? PlainText;

    /// <summary>
    /// Creates a Base16 format. Either case is accepted when decoding, whichever case the format writes.
    /// </summary>
    /// <param name="id">The format's identifier.</param>
    /// <param name="name">The format's name.</param>
    /// <param name="provider">The alphabet to encode with.</param>
    /// <returns>Returns the format.</returns>
    private static TextFormat Base16(string id, string name, Base16FormatProvider provider) => new()
    {
        Id = id,
        Family = "Base16",
        Name = name,
        Decode = text => IBaseCodec.Base16.Decode(RemoveWhiteSpace(text), Base16FormatProvider.Invariant),
        Encode = bytes => IBaseCodec.Base16.Encode(bytes, provider)
    };

    /// <summary>
    /// Creates a Base32 format.
    /// </summary>
    /// <param name="id">The format's identifier.</param>
    /// <param name="name">The format's name.</param>
    /// <param name="provider">The alphabet and padding to use.</param>
    /// <returns>Returns the format.</returns>
    private static TextFormat Base32(string id, string name, Base32FormatProvider provider) => new()
    {
        Id = id,
        Family = "Base32",
        Name = name,
        Decode = text => IBaseCodec.Base32.Decode(RemoveWhiteSpace(text), provider),
        Encode = bytes => IBaseCodec.Base32.Encode(bytes, provider)
    };

    /// <summary>
    /// Creates a Base58 format.
    /// </summary>
    /// <param name="id">The format's identifier.</param>
    /// <param name="name">The format's name.</param>
    /// <param name="provider">The alphabet to use.</param>
    /// <returns>Returns the format.</returns>
    private static TextFormat Base58(string id, string name, Base58FormatProvider provider) => new()
    {
        Id = id,
        Family = "Base58",
        Name = name,
        Decode = text => IBaseCodec.Base58.Decode(RemoveWhiteSpace(text), provider),
        Encode = bytes => IBaseCodec.Base58.Encode(bytes, provider)
    };

    /// <summary>
    /// Creates a Base64 format.
    /// </summary>
    /// <param name="id">The format's identifier.</param>
    /// <param name="name">The format's name.</param>
    /// <param name="provider">The alphabet to use.</param>
    /// <returns>Returns the format.</returns>
    private static TextFormat Base64(string id, string name, Base64FormatProvider provider) => new()
    {
        Id = id,
        Family = "Base64",
        Name = name,
        Decode = text => IBaseCodec.Base64.Decode(RemoveWhiteSpace(text), provider),
        Encode = bytes => IBaseCodec.Base64.Encode(bytes, provider)
    };

    /// <summary>
    /// Removes white space, such as the line breaks of wrapped Base64, which no base encoding uses.
    /// </summary>
    /// <param name="text">The text to clean.</param>
    /// <returns>Returns the text without white space.</returns>
    private static string RemoveWhiteSpace(string text) => string.Concat(text.Where(character => !char.IsWhiteSpace(character)));
}
