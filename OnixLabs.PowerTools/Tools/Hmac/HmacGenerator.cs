using System.Security.Cryptography;
using OnixLabs.Security.Cryptography;

namespace OnixLabs.PowerTools.Tools.Hmac;

/// <summary>
/// Represents the computation of HMACs (RFC 2104) over SHA-1, SHA-2 and the ONIXLabs SHA-3.
/// </summary>
/// <remarks>
/// Why: .NET's own HMAC classes have no SHA-3 in the browser, so the construction is written once here, over any hash function: the hash of
/// the key, padded with 0x5c, followed by the hash of the key, padded with 0x36, followed by the message.
/// </remarks>
internal static class HmacGenerator
{
    /// <summary>
    /// The number of bytes read and hashed at a time from a file.
    /// </summary>
    private const int ChunkLength = 1024 * 1024;

    /// <summary>
    /// The byte the key is combined with for the inner hash.
    /// </summary>
    private const byte InnerPad = 0x36;

    /// <summary>
    /// The byte the key is combined with for the outer hash.
    /// </summary>
    private const byte OuterPad = 0x5c;

    /// <summary>
    /// Gets the algorithms the HMAC generator offers, in the order they're listed.
    /// </summary>
    /// <value>HMAC with SHA-1, the SHA-2 family and the SHA-3 family.</value>
    public static IReadOnlyList<HmacAlgorithmOption> Algorithms { get; } =
    [
        // Why: HMAC-SHA-1 is still sound, unlike SHA-1 alone, and older APIs still sign with it.
#pragma warning disable CA5350
        new() { Id = "hmac-sha1", Family = "SHA-1", Name = "HMAC-SHA-1 (160 bits)", BlockSize = 64, Create = SHA1.Create },
#pragma warning restore CA5350
        new() { Id = "hmac-sha256", Family = "SHA-2", Name = "HMAC-SHA-256", BlockSize = 64, Create = SHA256.Create },
        new() { Id = "hmac-sha384", Family = "SHA-2", Name = "HMAC-SHA-384", BlockSize = 128, Create = SHA384.Create },
        new() { Id = "hmac-sha512", Family = "SHA-2", Name = "HMAC-SHA-512", BlockSize = 128, Create = SHA512.Create },
        new() { Id = "hmac-sha3-224", Family = "SHA-3", Name = "HMAC-SHA3-224", BlockSize = 144, Create = Sha3.CreateSha3Hash224 },
        new() { Id = "hmac-sha3-256", Family = "SHA-3", Name = "HMAC-SHA3-256", BlockSize = 136, Create = Sha3.CreateSha3Hash256 },
        new() { Id = "hmac-sha3-384", Family = "SHA-3", Name = "HMAC-SHA3-384", BlockSize = 104, Create = Sha3.CreateSha3Hash384 },
        new() { Id = "hmac-sha3-512", Family = "SHA-3", Name = "HMAC-SHA3-512", BlockSize = 72, Create = Sha3.CreateSha3Hash512 }
    ];

    /// <summary>
    /// Finds the algorithm with the specified identifier.
    /// </summary>
    /// <param name="id">The algorithm's identifier.</param>
    /// <returns>Returns the algorithm, or HMAC-SHA-256 if no algorithm has the identifier.</returns>
    public static HmacAlgorithmOption Find(string id) => Algorithms.FirstOrDefault(algorithm => algorithm.Id == id) ?? Algorithms[1];

    /// <summary>
    /// Computes the HMAC of a message.
    /// </summary>
    /// <param name="algorithm">The hash function to key.</param>
    /// <param name="key">The secret key, of any length.</param>
    /// <param name="message">The message.</param>
    /// <returns>Returns the HMAC.</returns>
    public static byte[] Compute(HmacAlgorithmOption algorithm, ReadOnlySpan<byte> key, ReadOnlySpan<byte> message)
    {
        using HashAlgorithm inner = algorithm.Create();
        byte[] blockKey = ToBlockKey(algorithm, key);

        inner.TransformBlock(Pad(blockKey, InnerPad), 0, blockKey.Length, null, 0);
        inner.TransformFinalBlock(message.ToArray(), 0, message.Length);

        return Finish(algorithm, blockKey, inner);
    }

    /// <summary>
    /// Computes the HMAC of a stream, such as an uploaded file, a piece at a time, reporting progress as it goes.
    /// </summary>
    /// <param name="algorithm">The hash function to key.</param>
    /// <param name="key">The secret key, of any length.</param>
    /// <param name="stream">The message, read to its end.</param>
    /// <param name="progress">Receives the number of bytes read so far, after each piece.</param>
    /// <param name="cancellationToken">A token that stops the computation.</param>
    /// <returns>Returns the HMAC.</returns>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is cancelled.</exception>
    public static async Task<byte[]> ComputeAsync(
        HmacAlgorithmOption algorithm,
        byte[] key,
        Stream stream,
        IProgress<long> progress,
        CancellationToken cancellationToken)
    {
        using HashAlgorithm inner = algorithm.Create();
        byte[] blockKey = ToBlockKey(algorithm, key);
        byte[] buffer = new byte[ChunkLength];
        long total = 0;
        int read;

        inner.TransformBlock(Pad(blockKey, InnerPad), 0, blockKey.Length, null, 0);

        // Why: a piece at a time, yielding between pieces, keeps the page responsive and a large file out of memory, as in the hash generator.
        while ((read = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            inner.TransformBlock(buffer, 0, read, null, 0);
            total += read;
            progress.Report(total);
            await Task.Yield();
        }

        inner.TransformFinalBlock([], 0, 0);
        return Finish(algorithm, blockKey, inner);
    }

    /// <summary>
    /// Fits a key to the hash function's block: hashed first if it's longer than a block, then padded with zeros to a block.
    /// </summary>
    /// <param name="algorithm">The hash function.</param>
    /// <param name="key">The key.</param>
    /// <returns>Returns the key, one block long.</returns>
    private static byte[] ToBlockKey(HmacAlgorithmOption algorithm, ReadOnlySpan<byte> key)
    {
        byte[] blockKey = new byte[algorithm.BlockSize];

        if (key.Length > algorithm.BlockSize)
        {
            using HashAlgorithm hash = algorithm.Create();
            hash.ComputeHash(key.ToArray()).CopyTo(blockKey, 0);
        }
        else
        {
            key.CopyTo(blockKey);
        }

        return blockKey;
    }

    /// <summary>
    /// Completes an HMAC from its inner hash: the hash of the key combined with the outer pad, followed by the inner hash.
    /// </summary>
    /// <param name="algorithm">The hash function.</param>
    /// <param name="blockKey">The key, one block long.</param>
    /// <param name="inner">The finished inner hash.</param>
    /// <returns>Returns the HMAC.</returns>
    private static byte[] Finish(HmacAlgorithmOption algorithm, byte[] blockKey, HashAlgorithm inner)
    {
        byte[] innerHash = inner.Hash ?? throw new InvalidOperationException("The inner hash wasn't computed.");
        using HashAlgorithm outer = algorithm.Create();

        outer.TransformBlock(Pad(blockKey, OuterPad), 0, blockKey.Length, null, 0);
        outer.TransformFinalBlock(innerHash, 0, innerHash.Length);

        return outer.Hash ?? throw new InvalidOperationException("The outer hash wasn't computed.");
    }

    /// <summary>
    /// Combines each byte of a key with a pad byte.
    /// </summary>
    /// <param name="blockKey">The key, one block long.</param>
    /// <param name="pad">The pad byte: 0x36 for the inner hash, 0x5c for the outer.</param>
    /// <returns>Returns the padded key.</returns>
    private static byte[] Pad(byte[] blockKey, byte pad) => [.. blockKey.Select(value => (byte)(value ^ pad))];
}
