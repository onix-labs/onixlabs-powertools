namespace OnixLabs.PowerTools.Tools.Guids;

/// <summary>
/// Represents how the GUID generator writes each GUID.
/// </summary>
internal sealed record GuidFormat
{
    /// <summary>
    /// Gets a value indicating whether the groups of digits are separated by hyphens.
    /// </summary>
    /// <value><see langword="true"/> for <c>0f8fad5b-d9cb-469f-…</c>; <see langword="false"/> for <c>0f8fad5bd9cb469f…</c>.</value>
    public bool HasHyphens { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the GUID is wrapped in braces.
    /// </summary>
    /// <value><see langword="true"/> for <c>{…}</c>; otherwise, <see langword="false"/>.</value>
    public bool HasBraces { get; init; }

    /// <summary>
    /// Gets a value indicating whether the GUID is wrapped in double quotes, outside any braces.
    /// </summary>
    /// <value><see langword="true"/> for <c>"…"</c>; otherwise, <see langword="false"/>.</value>
    public bool HasQuotes { get; init; }

    /// <summary>
    /// Gets a value indicating whether the GUID is followed by a comma, ready to paste into a list.
    /// </summary>
    /// <value><see langword="true"/> for <c>…,</c>; otherwise, <see langword="false"/>.</value>
    public bool HasComma { get; init; }

    /// <summary>
    /// Gets a value indicating whether the hexadecimal digits are upper case.
    /// </summary>
    /// <value><see langword="true"/> for upper case; <see langword="false"/> for lower case.</value>
    public bool IsUppercase { get; init; }

    /// <summary>
    /// Writes a GUID in this format.
    /// </summary>
    /// <param name="guid">The GUID to write.</param>
    /// <returns>Returns the formatted GUID, such as <c>"{0F8FAD5B-D9CB-469F-A165-70867728950E}",</c>.</returns>
    public string Write(Guid guid)
    {
        string digits = guid.ToString(this.HasHyphens ? "D" : "N");
        digits = this.IsUppercase ? digits.ToUpperInvariant() : digits;

        string braced = this.HasBraces ? $"{{{digits}}}" : digits;
        string quoted = this.HasQuotes ? $"\"{braced}\"" : braced;
        return this.HasComma ? $"{quoted}," : quoted;
    }
}
