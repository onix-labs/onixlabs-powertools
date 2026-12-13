using System.Security.Cryptography;

namespace OnixLabs.PowerTools.Tools.Hmac;

/// <summary>
/// Represents a hash function the HMAC generator can key.
/// </summary>
internal sealed record HmacAlgorithmOption
{
    /// <summary>
    /// Gets the identifier the algorithm is selected by.
    /// </summary>
    /// <value>A stable, kebab-case identifier, such as <c>hmac-sha256</c>.</value>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the family the algorithm belongs to, which groups it in a list.
    /// </summary>
    /// <value>The family's name, such as <c>SHA-2</c>.</value>
    public required string Family { get; init; }

    /// <summary>
    /// Gets the name of the algorithm.
    /// </summary>
    /// <value>The name shown in the list, such as <c>HMAC-SHA-256</c>.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the block size of the hash function, which the key is padded or hashed to fit.
    /// </summary>
    /// <value>The block size in bytes: 64 for SHA-1 and SHA-256, 128 for SHA-384 and SHA-512, and the rate for SHA-3, such as 136 for SHA3-256.</value>
    public required int BlockSize { get; init; }

    /// <summary>
    /// Gets the creation of the hash function.
    /// </summary>
    /// <value>A delegate that returns a new instance of the hash function.</value>
    public required Func<HashAlgorithm> Create { get; init; }
}
