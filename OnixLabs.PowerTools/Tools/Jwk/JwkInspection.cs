namespace OnixLabs.PowerTools.Tools.Jwk;

/// <summary>
/// Represents what the JWK inspector found in a public key.
/// </summary>
internal sealed record JwkInspection
{
    /// <summary>
    /// Gets a short description of the key.
    /// </summary>
    /// <value>The key type and curve, such as <c>OKP · Ed25519</c>.</value>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the key's members, explained.
    /// </summary>
    /// <value>Each public member of the key, in the order it was written.</value>
    public required IReadOnlyList<JwkMember> Members { get; init; }

    /// <summary>
    /// Gets the key's RFC 7638 thumbprint in base64url, the form often used as a key ID.
    /// </summary>
    /// <value>The SHA-256 thumbprint, base64url-encoded without padding.</value>
    public required string ThumbprintBase64Url { get; init; }

    /// <summary>
    /// Gets the key's RFC 7638 thumbprint in hexadecimal.
    /// </summary>
    /// <value>The SHA-256 thumbprint, in lower-case hexadecimal.</value>
    public required string ThumbprintHex { get; init; }

    /// <summary>
    /// Gets the public key as JSON, as the library writes it.
    /// </summary>
    /// <value>The key's public members, indented.</value>
    public required string PublicJson { get; init; }

    /// <summary>
    /// Gets the public key in PEM, as a SubjectPublicKeyInfo.
    /// </summary>
    /// <value>The PEM, or <see langword="null"/> if this key can't be converted here, with the reason in <see cref="PemNote"/>.</value>
    public string? Pem { get; init; }

    /// <summary>
    /// Gets why the key couldn't be converted to PEM.
    /// </summary>
    /// <value>A sentence in plain words, or <see langword="null"/> if <see cref="Pem"/> holds the PEM.</value>
    public string? PemNote { get; init; }

    /// <summary>
    /// Gets a value indicating whether private members were removed from the key before it was read.
    /// </summary>
    /// <value><see langword="true"/> if the key as pasted included its private part; otherwise, <see langword="false"/>.</value>
    public bool HadPrivateMembers { get; init; }

    /// <summary>
    /// Gets a note about the input, such as that only the first key of a set is shown.
    /// </summary>
    /// <value>A sentence in plain words, or <see langword="null"/> if there's nothing to say.</value>
    public string? Note { get; init; }
}
