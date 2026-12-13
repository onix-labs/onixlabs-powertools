using OnixLabs.Core.Text;

namespace OnixLabs.PowerTools.Tools.Hmac;

/// <summary>
/// Represents how a secret key is written: as text, or as bytes in hexadecimal or Base64.
/// </summary>
internal static class KeyFormat
{
    /// <summary>
    /// Gets the formats a key can be written in, in the order they're listed.
    /// </summary>
    /// <value>Each format's identifier and name.</value>
    public static IReadOnlyList<(string Id, string Name)> All { get; } = [("text", "Text (UTF-8)"), ("hex", "Hexadecimal"), ("base64", "Base64")];

    /// <summary>
    /// Reads a key written in the specified format.
    /// </summary>
    /// <param name="text">The key as typed.</param>
    /// <param name="formatId">The identifier of its format.</param>
    /// <param name="key">When this method returns, contains the key's bytes, or nothing if the text isn't valid in the format.</param>
    /// <returns>Returns <see langword="true"/> if the key was read; otherwise, <see langword="false"/>.</returns>
    public static bool TryRead(string text, string formatId, out byte[] key)
    {
        string compact = string.Concat(text.Where(character => !char.IsWhiteSpace(character)));

        switch (formatId)
        {
            case "hex":
                return IBaseCodec.Base16.TryDecode(compact, Base16FormatProvider.Invariant, out key);
            case "base64":
                return IBaseCodec.Base64.TryDecode(compact, Base64FormatProvider.Rfc4648, out key);
            default:
                key = System.Text.Encoding.UTF8.GetBytes(text);
                return true;
        }
    }
}
