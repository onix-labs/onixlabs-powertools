using OnixLabs.PowerTools.Tools.Hashing;

namespace OnixLabs.PowerTools.UnitTests.Hashing;

/// <summary>
/// Verifies the hash generator against the published test vectors.
/// </summary>
public sealed class HashGeneratorTests
{
    /// <summary>
    /// Verifies the hash of "abc", the standard test message of FIPS 180 and FIPS 202.
    /// </summary>
    /// <param name="id">The identifier of the algorithm.</param>
    /// <param name="expected">The published hash of "abc".</param>
    [Theory]
    [InlineData("sha1", "a9993e364706816aba3e25717850c26c9cd0d89d")]
    [InlineData("sha256", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
    [InlineData("sha3-256", "3a985da74fe225b2045c172d6bd390bd855f086e3e9d525b46bfe24511431532")]
    public void Compute_Abc_ReturnsPublishedHash(string id, string expected)
    {
        string hash = HashGenerator.Compute(HashGenerator.Find(id), "abc", 32);

        Assert.Equal(expected, hash);
    }

    /// <summary>
    /// Verifies that SHAKE gives as many bytes as asked for, and that fixed-length algorithms ignore the length.
    /// </summary>
    [Fact]
    public void Compute_OutputLength_AppliesOnlyToShake()
    {
        string shake = HashGenerator.Compute(HashGenerator.Find("shake256"), "abc", 100);
        string sha512 = HashGenerator.Compute(HashGenerator.Find("sha512"), "abc", 100);

        Assert.Equal(200, shake.Length);
        Assert.Equal(128, sha512.Length);
    }

    /// <summary>
    /// Verifies that hashing a stream a piece at a time, as a file is hashed, gives the same hash as hashing it whole, and reports progress.
    /// </summary>
    /// <param name="id">The identifier of the algorithm.</param>
    /// <returns>Returns a task that completes once the hashes are compared.</returns>
    [Theory]
    [InlineData("sha256")]
    [InlineData("sha3-512")]
    [InlineData("shake256")]
    public async Task ComputeAsync_LargeStream_MatchesTheWholeHash(string id)
    {
        HashAlgorithmOption algorithm = HashGenerator.Find(id);
        string text = string.Concat(Enumerable.Repeat("ONIXLabs ", 400_000));
        using MemoryStream stream = new(System.Text.Encoding.UTF8.GetBytes(text));
        List<long> reports = [];

        string streamed = await HashGenerator.ComputeAsync(algorithm, stream, 64, new SynchronousProgress(reports.Add), TestContext.Current.CancellationToken);

        Assert.Equal(HashGenerator.Compute(algorithm, text, 64), streamed);
        Assert.True(reports.Count > 1);
        Assert.Equal(stream.Length, reports[^1]);
    }

    /// <summary>
    /// Verifies that every algorithm on offer can hash.
    /// </summary>
    [Fact]
    public void Compute_EveryAlgorithm_ReturnsAHash() =>
        Assert.All(HashGenerator.Algorithms, algorithm => Assert.NotEmpty(HashGenerator.Compute(algorithm, "ONIXLabs", 32)));

    /// <summary>
    /// Represents progress reported straight away, rather than posted to a synchronization context as <see cref="Progress{T}"/> does.
    /// </summary>
    /// <param name="report">What to do with each report.</param>
    private sealed class SynchronousProgress(Action<long> report) : IProgress<long>
    {
        /// <inheritdoc/>
        public void Report(long value) => report(value);
    }
}
