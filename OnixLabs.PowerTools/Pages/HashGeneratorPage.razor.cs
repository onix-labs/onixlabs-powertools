using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using OnixLabs.PowerTools.Tools;
using OnixLabs.PowerTools.Tools.Hashing;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the hash generator: text hashed as it's typed, or a file hashed as it's chosen, with the algorithm of the person's choice.
/// </summary>
public sealed partial class HashGeneratorPage : ComponentBase, IDisposable
{
    /// <summary>
    /// The hash of the text or file, in lower-case hexadecimal, or an empty string while there's nothing to show.
    /// </summary>
    private string hash = string.Empty;

    /// <summary>
    /// A value indicating whether a file is hashed rather than text.
    /// </summary>
    private bool isFileMode;

    /// <summary>
    /// The file chosen, or <see langword="null"/> if none has been.
    /// </summary>
    private IBrowserFile? file;

    /// <summary>
    /// The number of bytes of the file hashed so far.
    /// </summary>
    private long bytesHashed;

    /// <summary>
    /// A value indicating whether a file is being hashed.
    /// </summary>
    private bool isHashing;

    /// <summary>
    /// What went wrong reading the file, or <see langword="null"/> if nothing did.
    /// </summary>
    private string? fileError;

    /// <summary>
    /// Stops the hashing of a file when the file, the algorithm or the page changes.
    /// </summary>
    private CancellationTokenSource? hashing;

    /// <summary>
    /// Gets or sets the text to hash.
    /// </summary>
    /// <value>The text, as typed or pasted.</value>
    private string InputText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the algorithm to hash with.
    /// </summary>
    /// <value>The identifier of one of <see cref="HashGenerator.Algorithms"/>.</value>
    private string AlgorithmId { get; set; } = "sha256";

    /// <summary>
    /// Gets or sets the output length, in bytes, of an extendable-output function.
    /// </summary>
    /// <value>A whole number from 1 to <see cref="HashGenerator.MaximumOutputLength"/>; values outside that are brought within it.</value>
    private int OutputLength
    {
        get;
        set => field = int.Clamp(value, 1, HashGenerator.MaximumOutputLength);
    } = 32;

    /// <summary>
    /// Gets the algorithm to hash with.
    /// </summary>
    /// <value>The selected algorithm.</value>
    private HashAlgorithmOption Algorithm => HashGenerator.Find(this.AlgorithmId);

    /// <summary>
    /// Gets how far through the file the hashing is.
    /// </summary>
    /// <value>A percentage from 0 to 100.</value>
    private double Progress => this.file is { Size: > 0 } chosen ? 100.0 * this.bytesHashed / chosen.Size : 0;

    /// <summary>
    /// Stops any hashing in progress.
    /// </summary>
    public void Dispose() => this.StopHashing();

    /// <summary>
    /// Initializes the page with the hash of empty text, which every algorithm defines.
    /// </summary>
    /// <returns>Returns a task that completes once the hash is shown.</returns>
    protected override Task OnInitializedAsync() => this.CalculateAsync();

    /// <summary>
    /// Switches between hashing text and hashing a file.
    /// </summary>
    /// <param name="fileMode"><see langword="true"/> to hash a file; <see langword="false"/> to hash text.</param>
    /// <returns>Returns a task that completes once the hash is shown.</returns>
    private Task SelectModeAsync(bool fileMode)
    {
        this.isFileMode = fileMode;
        return this.CalculateAsync();
    }

    /// <summary>
    /// Takes the file chosen or dropped, and hashes it.
    /// </summary>
    /// <param name="change">The change, carrying the file.</param>
    /// <returns>Returns a task that completes once the file has been hashed.</returns>
    private Task OnFileChosenAsync(InputFileChangeEventArgs change)
    {
        this.file = change.File;
        return this.CalculateAsync();
    }

    /// <summary>
    /// Hashes the text or file with the current settings.
    /// </summary>
    /// <returns>Returns a task that completes once the hash is shown.</returns>
    private async Task CalculateAsync()
    {
        this.StopHashing();
        this.fileError = null;

        if (!this.isFileMode)
        {
            this.hash = HashGenerator.Compute(this.Algorithm, this.InputText, this.OutputLength);
            return;
        }

        this.hash = string.Empty;

        if (this.file is not IBrowserFile chosen)
            return;

        if (chosen.Size > HashGenerator.MaximumFileLength)
        {
            this.fileError = $"That file is {ByteSize.Describe(chosen.Size)}; files of up to {ByteSize.Describe(HashGenerator.MaximumFileLength)} can be hashed.";
            return;
        }

        await this.HashFileAsync(chosen);
    }

    /// <summary>
    /// Hashes a file, showing progress, unless something else is chosen first.
    /// </summary>
    /// <param name="chosen">The file to hash.</param>
    /// <returns>Returns a task that completes once the file has been hashed, or the hashing stopped.</returns>
    private async Task HashFileAsync(IBrowserFile chosen)
    {
        CancellationTokenSource cancellation = new();
        this.hashing = cancellation;
        this.bytesHashed = 0;
        this.isHashing = true;

        Progress<long> progress = new(bytes =>
        {
            this.bytesHashed = bytes;
            this.StateHasChanged();
        });

        try
        {
            await using Stream stream = chosen.OpenReadStream(HashGenerator.MaximumFileLength, cancellation.Token);
            this.hash = await HashGenerator.ComputeAsync(this.Algorithm, stream, this.OutputLength, progress, cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            // Why: the file, the algorithm or the page changed; whatever replaced this hashing shows its own result.
        }
        catch (IOException exception)
        {
            this.fileError = $"The file couldn't be read: {exception.Message}";
        }
        finally
        {
            if (this.hashing == cancellation)
                this.isHashing = false;
        }
    }

    /// <summary>
    /// Stops any hashing in progress.
    /// </summary>
    private void StopHashing()
    {
        this.hashing?.Cancel();
        this.hashing?.Dispose();
        this.hashing = null;
        this.isHashing = false;
    }
}
