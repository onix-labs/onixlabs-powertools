using System.Security.Cryptography;

namespace OnixLabs.PowerTools.Tools.Hashing;

/// <summary>
/// Represents a hash algorithm the hash generator offers.
/// </summary>
internal sealed record HashAlgorithmOption
{
    /// <summary>
    /// Gets the identifier the algorithm is selected by.
    /// </summary>
    /// <value>A stable, kebab-case identifier, such as <c>sha3-256</c>.</value>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the family the algorithm belongs to, which groups it in a list.
    /// </summary>
    /// <value>The family's name, such as <c>SHA-3</c>.</value>
    public required string Family { get; init; }

    /// <summary>
    /// Gets the name of the algorithm.
    /// </summary>
    /// <value>The name shown in the list, as the old site named it, such as <c>SHA-3 (256 bits)</c>.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets a value indicating whether the algorithm's output length is chosen, as SHAKE's is, rather than fixed.
    /// </summary>
    /// <value><see langword="true"/> for an extendable-output function; otherwise, <see langword="false"/>.</value>
    public bool IsExtendable { get; init; }

    /// <summary>
    /// Gets the creation of the algorithm.
    /// </summary>
    /// <value>A delegate that takes the output length in bytes, which only extendable algorithms use, and returns a new instance.</value>
    public required Func<int, HashAlgorithm> Create { get; init; }
}
