using OnixLabs.Security.Cryptography;

namespace OnixLabs.PowerTools.Tools.Merkle;

/// <summary>
/// Represents one entry of a Merkle tree: the bytes a leaf is made from, and how it was given.
/// </summary>
/// <param name="Label">What the entry is, as people will recognise it: the line as typed, or the file's name.</param>
/// <param name="Value">The entry's bytes, which the tree hashes into its leaf.</param>
internal sealed record MerkleEntry(string Label, Hash Value);
