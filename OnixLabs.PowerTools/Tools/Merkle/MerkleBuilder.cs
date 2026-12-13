using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using OnixLabs.Core.Text;
using OnixLabs.PowerTools.Tools.Hashing;
using OnixLabs.Security.Cryptography;

namespace OnixLabs.PowerTools.Tools.Merkle;

/// <summary>
/// Represents the building of RFC 9162 Merkle trees with the ONIXLabs <see cref="MerkleTree"/>, and their inclusion and consistency proofs.
/// </summary>
internal static class MerkleBuilder
{
    /// <summary>
    /// The most entries a tree can be built from, which keeps the page responsive.
    /// </summary>
    public const int MaximumEntries = 10_000;

    /// <summary>
    /// The identifiers, among the hash generator's algorithms, of those a tree can be built with: fixed-length SHA-2 and SHA-3.
    /// </summary>
    private static readonly string[] AlgorithmIds = ["sha256", "sha384", "sha512", "sha3-256", "sha3-384", "sha3-512"];

    /// <summary>
    /// Gets the hash algorithms a tree can be built with.
    /// </summary>
    /// <value>SHA-256, SHA-384 and SHA-512, and SHA3-256, SHA3-384 and SHA3-512.</value>
    public static IReadOnlyList<HashAlgorithmOption> Algorithms { get; } = [.. AlgorithmIds.Select(HashGenerator.Find)];

    /// <summary>
    /// Reads entries from text, one per line, ignoring blank lines.
    /// </summary>
    /// <param name="text">The entries, one per line.</param>
    /// <param name="isHex">A value indicating whether each line is bytes in hexadecimal, rather than text whose UTF-8 bytes are the entry.</param>
    /// <param name="entries">When this method returns, contains the entries, or as many as were read before a problem.</param>
    /// <param name="error">When this method returns, contains what's wrong with the text, or <see langword="null"/> if nothing is.</param>
    /// <returns>Returns <see langword="true"/> if every line was read; otherwise, <see langword="false"/>.</returns>
    public static bool TryReadEntries(string text, bool isHex, out IReadOnlyList<MerkleEntry> entries, out string? error)
    {
        List<MerkleEntry> read = [];
        string[] lines = text.Split('\n');
        entries = read;
        error = null;

        for (int index = 0; index < lines.Length; index++)
        {
            string line = lines[index].TrimEnd('\r');

            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (read.Count == MaximumEntries)
            {
                error = $"A tree can have up to {MaximumEntries:N0} entries.";
                return false;
            }

            if (!isHex)
            {
                read.Add(new MerkleEntry(line, new Hash(System.Text.Encoding.UTF8.GetBytes(line))));
                continue;
            }

            if (!IBaseCodec.Base16.TryDecode(line.Trim(), Base16FormatProvider.Invariant, out byte[] bytes))
            {
                error = $"Line {(index + 1).ToString(CultureInfo.InvariantCulture)} isn't hexadecimal.";
                return false;
            }

            read.Add(new MerkleEntry(line.Trim(), new Hash(bytes)));
        }

        return true;
    }

    /// <summary>
    /// Builds a tree from entries.
    /// </summary>
    /// <param name="entries">The entries, in order.</param>
    /// <param name="algorithm">The hash algorithm.</param>
    /// <returns>Returns the tree.</returns>
    public static MerkleTree Build(IReadOnlyList<MerkleEntry> entries, HashAlgorithmOption algorithm) =>
        MerkleTree.Create(entries.Select(entry => entry.Value), CreateFactory(algorithm));

    /// <summary>
    /// Computes the leaf hash of an entry, as RFC 9162 defines it: the hash of a zero byte followed by the entry.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <param name="algorithm">The hash algorithm.</param>
    /// <returns>Returns the leaf hash.</returns>
    public static Hash ComputeLeafHash(MerkleEntry entry, HashAlgorithmOption algorithm)
    {
        using HashAlgorithm hash = algorithm.Create(0);
        return Hash.Compute(hash, [0x00, .. entry.Value.AsReadOnlySpan()]);
    }

    /// <summary>
    /// Produces the proof that an entry is in a tree, and checks it against the tree's root.
    /// </summary>
    /// <param name="tree">The tree.</param>
    /// <param name="entries">The tree's entries.</param>
    /// <param name="index">The zero-based index of the entry.</param>
    /// <param name="algorithm">The hash algorithm the tree was built with.</param>
    /// <returns>Returns the proof, and whether it checks out.</returns>
    public static (MerkleInclusionProof Proof, bool IsValid) ProveInclusion(MerkleTree tree, IReadOnlyList<MerkleEntry> entries, int index, HashAlgorithmOption algorithm)
    {
        MerkleInclusionProof proof = tree.GetInclusionProof(index);
        return (proof, proof.Verify(entries[index].Value, tree.Hash, CreateFactory(algorithm)));
    }

    /// <summary>
    /// Produces the proof that a tree's first entries made an earlier tree, and checks it against both roots.
    /// </summary>
    /// <param name="tree">The tree.</param>
    /// <param name="fromCount">The number of entries in the earlier tree, from 1 to the tree's count.</param>
    /// <param name="algorithm">The hash algorithm the tree was built with.</param>
    /// <returns>Returns the proof, the earlier tree's root, and whether the proof checks out.</returns>
    public static (MerkleConsistencyProof Proof, Hash FromRoot, bool IsValid) ProveConsistency(MerkleTree tree, int fromCount, HashAlgorithmOption algorithm)
    {
        MerkleConsistencyProof proof = tree.GetConsistencyProof(fromCount);
        Hash fromRoot = tree.GetHash(fromCount);
        return (proof, fromRoot, proof.Verify(fromRoot, tree.Hash, CreateFactory(algorithm)));
    }

    /// <summary>
    /// Writes a proof's path as JSON, to copy into another system.
    /// </summary>
    /// <param name="fields">The proof's numeric fields, such as its leaf index and tree size, by name.</param>
    /// <param name="path">The proof's path of hashes.</param>
    /// <returns>Returns the proof as indented JSON, with each hash in lower-case hexadecimal.</returns>
    public static string ToJson(IEnumerable<(string Name, long Value)> fields, IEnumerable<Hash> path)
    {
        StringBuilder json = new("{\n");

        foreach ((string name, long value) in fields)
            json.Append(CultureInfo.InvariantCulture, $"  \"{name}\": {value},\n");

        json.Append("  \"path\": [");
        json.AppendJoin(",", path.Select(hash => $"\n    \"{hash}\""));
        json.Append(path.Any() ? "\n  ]\n}" : "]\n}");
        return json.ToString();
    }

    /// <summary>
    /// Creates the factory the tree takes, so it gets a fresh hash algorithm whenever it needs one.
    /// </summary>
    /// <param name="algorithm">The hash algorithm.</param>
    /// <returns>Returns the factory.</returns>
    private static Func<HashAlgorithm> CreateFactory(HashAlgorithmOption algorithm) => () => algorithm.Create(0);
}
