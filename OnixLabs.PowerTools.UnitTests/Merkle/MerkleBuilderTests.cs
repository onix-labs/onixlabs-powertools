using OnixLabs.Core.Text;
using OnixLabs.PowerTools.Tools.Hashing;
using OnixLabs.PowerTools.Tools.Merkle;
using OnixLabs.Security.Cryptography;

namespace OnixLabs.PowerTools.UnitTests.Merkle;

/// <summary>
/// Verifies the Merkle tree tool against roots computed by hand, in Python, from RFC 9162's definition.
/// </summary>
public sealed class MerkleBuilderTests
{
    /// <summary>
    /// SHA-256, which the expected roots were computed with.
    /// </summary>
    private static readonly HashAlgorithmOption Sha256 = HashGenerator.Find("sha256");

    /// <summary>
    /// Verifies the root of trees of one, two and three entries: a leaf is H(0x00 ‖ entry), a node H(0x01 ‖ left ‖ right).
    /// </summary>
    /// <param name="text">The entries, one per line.</param>
    /// <param name="expectedRoot">The root computed by hand.</param>
    [Theory]
    [InlineData("alpha", "2a158d8afd48e3f88cb4195dfdb2a9e4817d95fa57fd34440d93f9aae5c4f82b")]
    [InlineData("alpha\nbravo", "fb33dff7b9f27b94d57431d3c72e3268e5dda9c4de3d2b0d34ab34146d6e6806")]
    [InlineData("alpha\n\nbravo\r\ncharlie\n", "d4186e3c05a620ce61397e838bfbd76e6f27e6d7daa13c59eb82a8e094608e1c")]
    public void Build_Entries_ReturnsTheRfc9162Root(string text, string expectedRoot)
    {
        Assert.True(MerkleBuilder.TryReadEntries(text, isHex: false, out IReadOnlyList<MerkleEntry> entries, out _));

        MerkleTree tree = MerkleBuilder.Build(entries, Sha256);

        Assert.Equal(expectedRoot, tree.Hash.ToString(Base16FormatProvider.Lowercase));
    }

    /// <summary>
    /// Verifies that the leaf hash of a single entry is the root of the tree of just that entry.
    /// </summary>
    [Fact]
    public void ComputeLeafHash_Entry_IsTheRootOfItsOwnTree()
    {
        Assert.True(MerkleBuilder.TryReadEntries("alpha", isHex: false, out IReadOnlyList<MerkleEntry> entries, out _));

        Hash leaf = MerkleBuilder.ComputeLeafHash(entries[0], Sha256);

        Assert.Equal("2a158d8afd48e3f88cb4195dfdb2a9e4817d95fa57fd34440d93f9aae5c4f82b", leaf.ToString(Base16FormatProvider.Lowercase));
    }

    /// <summary>
    /// Verifies that every entry's inclusion proof, and every earlier size's consistency proof, verify.
    /// </summary>
    [Fact]
    public void Prove_EveryEntryAndSize_Verifies()
    {
        Assert.True(MerkleBuilder.TryReadEntries("a\nb\nc\nd\ne\nf\ng", isHex: false, out IReadOnlyList<MerkleEntry> entries, out _));
        MerkleTree tree = MerkleBuilder.Build(entries, Sha256);

        Assert.All(Enumerable.Range(0, entries.Count), index => Assert.True(MerkleBuilder.ProveInclusion(tree, entries, index, Sha256).IsValid));
        Assert.All(Enumerable.Range(1, entries.Count), count => Assert.True(MerkleBuilder.ProveConsistency(tree, count, Sha256).IsValid));
    }

    /// <summary>
    /// Verifies that a hexadecimal entry that isn't hexadecimal is refused, naming its line.
    /// </summary>
    [Fact]
    public void TryReadEntries_InvalidHex_NamesTheLine()
    {
        bool isRead = MerkleBuilder.TryReadEntries("00ff\nnot hex", isHex: true, out _, out string? error);

        Assert.False(isRead);
        Assert.Equal("Line 2 isn't hexadecimal.", error);
    }
}
