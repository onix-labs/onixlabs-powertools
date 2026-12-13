using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using OnixLabs.PowerTools.Tools.Hashing;
using OnixLabs.PowerTools.Tools.Merkle;
using OnixLabs.Security.Cryptography;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the Merkle tree tool: an RFC 9162 tree built from lines or files as they're given, with inclusion and consistency proofs.
/// </summary>
public sealed partial class MerkleTreePage : ComponentBase, IDisposable
{
    /// <summary>
    /// The most leaves the leaves table lists.
    /// </summary>
    private const int LeavesShown = 100;

    /// <summary>
    /// The sources entries can come from, with their names.
    /// </summary>
    private static readonly (EntrySource Source, string Name)[] Sources = [(EntrySource.Text, "Text"), (EntrySource.Hex, "Hex"), (EntrySource.Files, "Files")];

    /// <summary>
    /// The tree's entries, in order.
    /// </summary>
    private IReadOnlyList<MerkleEntry> entries = [];

    /// <summary>
    /// The tree, or <see langword="null"/> if there are no entries yet.
    /// </summary>
    private MerkleTree? tree;

    /// <summary>
    /// What's wrong with the entries as typed, or <see langword="null"/> if nothing is.
    /// </summary>
    private string? error;

    /// <summary>
    /// Where the entries come from.
    /// </summary>
    private EntrySource source = EntrySource.Text;

    /// <summary>
    /// The files chosen, when the entries come from files.
    /// </summary>
    private IReadOnlyList<IBrowserFile> files = [];

    /// <summary>
    /// The number of bytes of the files hashed so far.
    /// </summary>
    private long bytesHashed;

    /// <summary>
    /// A value indicating whether files are being hashed.
    /// </summary>
    private bool isWorking;

    /// <summary>
    /// Stops the hashing of files when the files, the algorithm or the page changes.
    /// </summary>
    private CancellationTokenSource? working;

    /// <summary>
    /// The inclusion proof's path, in hexadecimal.
    /// </summary>
    private IReadOnlyList<string> inclusionPath = [];

    /// <summary>
    /// A value indicating whether the inclusion proof verifies.
    /// </summary>
    private bool isInclusionValid;

    /// <summary>
    /// The inclusion proof, as JSON.
    /// </summary>
    private string inclusionJson = string.Empty;

    /// <summary>
    /// The consistency proof's path, in hexadecimal.
    /// </summary>
    private IReadOnlyList<string> consistencyPath = [];

    /// <summary>
    /// A value indicating whether the consistency proof verifies.
    /// </summary>
    private bool isConsistencyValid;

    /// <summary>
    /// The consistency proof, as JSON.
    /// </summary>
    private string consistencyJson = string.Empty;

    /// <summary>
    /// The root of the earlier tree the consistency proof is from.
    /// </summary>
    private string fromRoot = string.Empty;

    /// <summary>
    /// Specifies where a tree's entries come from.
    /// </summary>
    private enum EntrySource
    {
        /// <summary>
        /// Lines of text, whose UTF-8 bytes are the entries.
        /// </summary>
        Text,

        /// <summary>
        /// Lines of hexadecimal, whose bytes are the entries.
        /// </summary>
        Hex,

        /// <summary>
        /// Files, whose hashes are the entries.
        /// </summary>
        Files
    }

    /// <summary>
    /// Gets or sets the entries as typed.
    /// </summary>
    /// <value>One entry per line, starting with five, so the page opens with a tree.</value>
    private string EntriesText { get; set; } = "alpha\nbravo\ncharlie\ndelta\necho";

    /// <summary>
    /// Gets or sets the identifier of the hash algorithm.
    /// </summary>
    /// <value>The identifier of one of <see cref="MerkleBuilder.Algorithms"/>.</value>
    private string AlgorithmId { get; set; } = "sha256";

    /// <summary>
    /// Gets or sets the index of the entry the inclusion proof is for.
    /// </summary>
    /// <value>A zero-based index within the tree, kept within it as it's read, since the tree may have shrunk since it was set.</value>
    private int LeafIndex
    {
        get => int.Clamp(field, 0, int.Max(0, this.entries.Count - 1));
        set => field = int.Clamp(value, 0, int.Max(0, this.entries.Count - 1));
    }

    /// <summary>
    /// Gets or sets the size of the earlier tree the consistency proof is from.
    /// </summary>
    /// <value>A count from 1 to the tree's size, kept within it as it's read, since the tree may have shrunk since it was set.</value>
    private int FromCount
    {
        get => int.Clamp(field, 1, int.Max(1, this.entries.Count));
        set => field = int.Clamp(value, 1, int.Max(1, this.entries.Count));
    } = 1;

    /// <summary>
    /// Gets the hash algorithm.
    /// </summary>
    /// <value>The selected algorithm.</value>
    private HashAlgorithmOption Algorithm => MerkleBuilder.Algorithms.FirstOrDefault(algorithm => algorithm.Id == this.AlgorithmId) ?? MerkleBuilder.Algorithms[0];

    /// <summary>
    /// Gets how far through the files the hashing is.
    /// </summary>
    /// <value>A percentage from 0 to 100.</value>
    private double Progress => this.files.Sum(chosen => chosen.Size) is > 0 and long total ? 100.0 * this.bytesHashed / total : 0;

    /// <summary>
    /// Stops any hashing in progress.
    /// </summary>
    public void Dispose() => this.StopWorking();

    /// <summary>
    /// Builds the starting tree, so the page opens with an example.
    /// </summary>
    /// <returns>Returns a task that completes once the tree is built.</returns>
    protected override Task OnInitializedAsync() => this.BuildAsync();

    /// <summary>
    /// Switches where the entries come from.
    /// </summary>
    /// <param name="selected">The source.</param>
    /// <returns>Returns a task that completes once the tree is rebuilt.</returns>
    private Task SelectSourceAsync(EntrySource selected)
    {
        this.source = selected;
        return this.BuildAsync();
    }

    /// <summary>
    /// Takes the files chosen or dropped, and builds a tree from their hashes.
    /// </summary>
    /// <param name="change">The change, carrying the files.</param>
    /// <returns>Returns a task that completes once the tree is built.</returns>
    private Task OnFilesChosenAsync(InputFileChangeEventArgs change)
    {
        this.files = change.GetMultipleFiles(MerkleBuilder.MaximumEntries);
        return this.BuildAsync();
    }

    /// <summary>
    /// Builds the tree from the current entries and algorithm, then its proofs.
    /// </summary>
    /// <returns>Returns a task that completes once the tree is built, or the hashing of files stopped.</returns>
    private async Task BuildAsync()
    {
        this.StopWorking();
        this.error = null;

        if (this.source is EntrySource.Files)
        {
            this.entries = [];
            await this.ReadFilesAsync();
        }
        else if (!MerkleBuilder.TryReadEntries(this.EntriesText, this.source is EntrySource.Hex, out this.entries, out this.error))
        {
            this.entries = [];
        }

        this.tree = this.entries.Count > 0 ? MerkleBuilder.Build(this.entries, this.Algorithm) : null;
        this.Prove();
    }

    /// <summary>
    /// Hashes each file, in order, as an entry.
    /// </summary>
    /// <returns>Returns a task that completes once every file is hashed, or the hashing stopped.</returns>
    private async Task ReadFilesAsync()
    {
        CancellationTokenSource cancellation = new();
        HashAlgorithmOption algorithm = this.Algorithm;
        List<MerkleEntry> read = [];
        long done = 0;

        this.working = cancellation;
        this.bytesHashed = 0;
        this.isWorking = true;

        try
        {
            foreach (IBrowserFile chosen in this.files.Where(chosen => chosen.Size <= HashGenerator.MaximumFileLength))
            {
                long before = done;
                Progress<long> progress = new(bytes =>
                {
                    this.bytesHashed = before + bytes;
                    this.StateHasChanged();
                });

                await using Stream stream = chosen.OpenReadStream(HashGenerator.MaximumFileLength, cancellation.Token);
                string digest = await HashGenerator.ComputeAsync(algorithm, stream, 32, progress, cancellation.Token);
                read.Add(new MerkleEntry(chosen.Name, Hash.Parse(digest)));
                done += chosen.Size;
            }

            this.entries = read;
        }
        catch (OperationCanceledException)
        {
            // Why: the files, the algorithm or the page changed; whatever replaced this work builds its own tree.
        }
        finally
        {
            if (this.working == cancellation)
                this.isWorking = false;
        }
    }

    /// <summary>
    /// Produces and checks the inclusion and consistency proofs for the current choices.
    /// </summary>
    private void Prove()
    {
        if (this.tree is null)
            return;

        (MerkleInclusionProof inclusion, this.isInclusionValid) = MerkleBuilder.ProveInclusion(this.tree, this.entries, this.LeafIndex, this.Algorithm);
        this.inclusionPath = [.. inclusion.Path.Select(hash => hash.ToString())];
        this.inclusionJson = MerkleBuilder.ToJson([("leafIndex", inclusion.LeafIndex), ("treeSize", inclusion.TreeSize)], inclusion.Path);

        (MerkleConsistencyProof consistency, Hash earlier, this.isConsistencyValid) = MerkleBuilder.ProveConsistency(this.tree, this.FromCount, this.Algorithm);
        this.consistencyPath = [.. consistency.Path.Select(hash => hash.ToString())];
        this.consistencyJson = MerkleBuilder.ToJson([("fromSize", consistency.FromSize), ("toSize", consistency.ToSize)], consistency.Path);
        this.fromRoot = earlier.ToString();
    }

    /// <summary>
    /// Stops any hashing in progress.
    /// </summary>
    private void StopWorking()
    {
        this.working?.Cancel();
        this.working?.Dispose();
        this.working = null;
        this.isWorking = false;
    }
}
