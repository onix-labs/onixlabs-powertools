using System.Security.Cryptography;
using OnixLabs.Security.Cryptography;

namespace OnixLabs.PowerTools.Tools.Hashing;

/// <summary>
/// Represents the hashing of text, with .NET's SHA-1 and SHA-2 and the ONIXLabs SHA-3 implementations.
/// </summary>
internal static class HashGenerator
{
    /// <summary>
    /// The longest output, in bytes, an extendable-output function can be asked for.
    /// </summary>
    public const int MaximumOutputLength = 1024;

    /// <summary>
    /// The largest file that can be hashed: 2 GiB, which keeps a mistaken pick from holding the page for minutes.
    /// </summary>
    public const long MaximumFileLength = 2L * 1024 * 1024 * 1024;

    /// <summary>
    /// The number of bytes read and hashed at a time from a file.
    /// </summary>
    private const int ChunkLength = 1024 * 1024;

    /// <summary>
    /// Gets the algorithms the hash generator offers, in the order they're listed.
    /// </summary>
    /// <value>SHA-1, the SHA-2 family, and the SHA-3 family with its two extendable-output functions.</value>
    public static IReadOnlyList<HashAlgorithmOption> Algorithms { get; } =
    [
        // Why: SHA-1 is broken for security, but people still need it to check old checksums and Git object IDs, so it's offered, labelled.
#pragma warning disable CA5350
        new() { Id = "sha1", Family = "SHA-1", Name = "SHA-1 (160 bits, not for security)", Create = _ => SHA1.Create() },
#pragma warning restore CA5350
        new() { Id = "sha256", Family = "SHA-2", Name = "SHA-2 (256 bits)", Create = _ => SHA256.Create() },
        new() { Id = "sha384", Family = "SHA-2", Name = "SHA-2 (384 bits)", Create = _ => SHA384.Create() },
        new() { Id = "sha512", Family = "SHA-2", Name = "SHA-2 (512 bits)", Create = _ => SHA512.Create() },
        new() { Id = "sha3-224", Family = "SHA-3", Name = "SHA-3 (224 bits)", Create = _ => Sha3.CreateSha3Hash224() },
        new() { Id = "sha3-256", Family = "SHA-3", Name = "SHA-3 (256 bits)", Create = _ => Sha3.CreateSha3Hash256() },
        new() { Id = "sha3-384", Family = "SHA-3", Name = "SHA-3 (384 bits)", Create = _ => Sha3.CreateSha3Hash384() },
        new() { Id = "sha3-512", Family = "SHA-3", Name = "SHA-3 (512 bits)", Create = _ => Sha3.CreateSha3Hash512() },
        new() { Id = "shake128", Family = "SHA-3", Name = "SHA-3 SHAKE (128 bits)", IsExtendable = true, Create = Sha3.CreateSha3Shake128 },
        new() { Id = "shake256", Family = "SHA-3", Name = "SHA-3 SHAKE (256 bits)", IsExtendable = true, Create = Sha3.CreateSha3Shake256 }
    ];

    /// <summary>
    /// Finds the algorithm with the specified identifier.
    /// </summary>
    /// <param name="id">The algorithm's identifier.</param>
    /// <returns>Returns the algorithm, or SHA-256 if no algorithm has the identifier.</returns>
    public static HashAlgorithmOption Find(string id) => Algorithms.FirstOrDefault(algorithm => algorithm.Id == id) ?? Algorithms[1];

    /// <summary>
    /// Hashes text, encoded as UTF-8.
    /// </summary>
    /// <param name="algorithm">The algorithm to hash with.</param>
    /// <param name="text">The text to hash.</param>
    /// <param name="outputLength">The output length in bytes, for an extendable-output function, from 1 to <see cref="MaximumOutputLength"/>.</param>
    /// <returns>Returns the hash in lower-case hexadecimal.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="outputLength"/> is out of range.</exception>
    public static string Compute(HashAlgorithmOption algorithm, string text, int outputLength)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(outputLength, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(outputLength, MaximumOutputLength);

        using HashAlgorithm instance = algorithm.Create(outputLength);
        return Hash.Compute(instance, text.AsSpan(), System.Text.Encoding.UTF8).ToString();
    }

    /// <summary>
    /// Hashes a stream, such as an uploaded file, a piece at a time, reporting progress as it goes.
    /// </summary>
    /// <param name="algorithm">The algorithm to hash with.</param>
    /// <param name="stream">The stream to hash, read to its end.</param>
    /// <param name="outputLength">The output length in bytes, for an extendable-output function, from 1 to <see cref="MaximumOutputLength"/>.</param>
    /// <param name="progress">Receives the number of bytes hashed so far, after each piece.</param>
    /// <param name="cancellationToken">A token that stops the hashing.</param>
    /// <returns>Returns the hash in lower-case hexadecimal.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="outputLength"/> is out of range.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is cancelled.</exception>
    public static async Task<string> ComputeAsync(
        HashAlgorithmOption algorithm,
        Stream stream,
        int outputLength,
        IProgress<long> progress,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(outputLength, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(outputLength, MaximumOutputLength);

        using HashAlgorithm instance = algorithm.Create(outputLength);
        byte[] buffer = new byte[ChunkLength];
        long total = 0;
        int read;

        // Why: the browser runs .NET on one thread; hashing a piece at a time, and yielding between pieces, keeps the page responsive and
        // means a large file is never held in memory all at once.
        while ((read = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            instance.TransformBlock(buffer, 0, read, null, 0);
            total += read;
            progress.Report(total);
            await Task.Yield();
        }

        instance.TransformFinalBlock([], 0, 0);
        return new Hash(instance.Hash ?? throw new InvalidOperationException("The hash algorithm produced no hash.")).ToString();
    }
}
