namespace OnixLabs.PowerTools.Tools.Encoding;

/// <summary>
/// Represents a way of writing bytes as text: plain UTF-8 text, or one of the base-16, base-32, base-58 or base-64 encodings.
/// </summary>
internal sealed record TextFormat
{
    /// <summary>
    /// Gets the identifier the format is selected by.
    /// </summary>
    /// <value>A stable, kebab-case identifier, such as <c>base32-crockford</c>.</value>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the family the format belongs to, which groups it in a list.
    /// </summary>
    /// <value>The family's name, such as <c>Base32</c>.</value>
    public required string Family { get; init; }

    /// <summary>
    /// Gets the name of the format.
    /// </summary>
    /// <value>The name shown in the list, such as <c>Base32 (Crockford)</c>.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the conversion from text in this format to bytes.
    /// </summary>
    /// <value>A delegate that decodes the text, throwing when it isn't valid in this format.</value>
    public required Func<string, byte[]> Decode { get; init; }

    /// <summary>
    /// Gets the conversion from bytes to text in this format.
    /// </summary>
    /// <value>A delegate that encodes the bytes, throwing when they can't be written in this format.</value>
    public required Func<byte[], string> Encode { get; init; }
}
