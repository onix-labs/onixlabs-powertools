using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using OnixLabs.PowerTools.Tools.Hashing;
using OnixLabs.PowerTools.Tools.Hmac;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the HMAC generator: a message or file authenticated with a secret key, as it's typed or chosen.
/// </summary>
public sealed partial class HmacGeneratorPage : ComponentBase, IDisposable
{
    /// <summary>
    /// The HMAC in lower-case hexadecimal, or an empty string while there's nothing to show.
    /// </summary>
    private string hex = string.Empty;

    /// <summary>
    /// The HMAC in Base64, or an empty string while there's nothing to show.
    /// </summary>
    private string base64 = string.Empty;

    /// <summary>
    /// A value indicating whether a file is authenticated rather than text.
    /// </summary>
    private bool isFileMode;

    /// <summary>
    /// The file chosen, or <see langword="null"/> if none has been.
    /// </summary>
    private IBrowserFile? file;

    /// <summary>
    /// The number of bytes of the file read so far.
    /// </summary>
    private long bytesRead;

    /// <summary>
    /// A value indicating whether a file is being read.
    /// </summary>
    private bool isWorking;

    /// <summary>
    /// A value indicating whether the key as typed is valid in its format.
    /// </summary>
    private bool isKeyValid = true;

    /// <summary>
    /// The length of the key in bytes.
    /// </summary>
    private int keyLength;

    /// <summary>
    /// Stops the reading of a file when the file, key, algorithm or page changes.
    /// </summary>
    private CancellationTokenSource? working;

    /// <summary>
    /// Gets or sets the message to authenticate.
    /// </summary>
    /// <value>The message, as typed or pasted.</value>
    private string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the secret key as typed.
    /// </summary>
    /// <value>The key, in the chosen format.</value>
    private string KeyText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the key's format.
    /// </summary>
    /// <value>One of the identifiers in <see cref="KeyFormat.All"/>.</value>
    private string KeyFormatId { get; set; } = "text";

    /// <summary>
    /// Gets or sets the identifier of the algorithm.
    /// </summary>
    /// <value>The identifier of one of <see cref="HmacGenerator.Algorithms"/>.</value>
    private string AlgorithmId { get; set; } = "hmac-sha256";

    /// <summary>
    /// Gets how far through the file the reading is.
    /// </summary>
    /// <value>A percentage from 0 to 100.</value>
    private double Progress => this.file is { Size: > 0 } chosen ? 100.0 * this.bytesRead / chosen.Size : 0;

    /// <summary>
    /// Stops any reading in progress.
    /// </summary>
    public void Dispose() => this.StopWorking();

    /// <summary>
    /// Initializes the page with the HMAC of an empty message under an empty key.
    /// </summary>
    /// <returns>Returns a task that completes once the HMAC is shown.</returns>
    protected override Task OnInitializedAsync() => this.CalculateAsync();

    /// <summary>
    /// Switches between authenticating text and authenticating a file.
    /// </summary>
    /// <param name="fileMode"><see langword="true"/> for a file; <see langword="false"/> for text.</param>
    /// <returns>Returns a task that completes once the HMAC is shown.</returns>
    private Task SelectModeAsync(bool fileMode)
    {
        this.isFileMode = fileMode;
        return this.CalculateAsync();
    }

    /// <summary>
    /// Takes the file chosen or dropped, and authenticates it.
    /// </summary>
    /// <param name="change">The change, carrying the file.</param>
    /// <returns>Returns a task that completes once the file has been authenticated.</returns>
    private Task OnFileChosenAsync(InputFileChangeEventArgs change)
    {
        this.file = change.File;
        return this.CalculateAsync();
    }

    /// <summary>
    /// Computes the HMAC with the current settings.
    /// </summary>
    /// <returns>Returns a task that completes once the HMAC is shown.</returns>
    private async Task CalculateAsync()
    {
        this.StopWorking();
        this.Show(null);
        this.isKeyValid = KeyFormat.TryRead(this.KeyText, this.KeyFormatId, out byte[] key);
        this.keyLength = key.Length;

        if (!this.isKeyValid)
            return;

        HmacAlgorithmOption algorithm = HmacGenerator.Find(this.AlgorithmId);

        if (!this.isFileMode)
        {
            this.Show(HmacGenerator.Compute(algorithm, key, System.Text.Encoding.UTF8.GetBytes(this.Message)));
            return;
        }

        if (this.file is IBrowserFile chosen && chosen.Size <= HashGenerator.MaximumFileLength)
            await this.AuthenticateFileAsync(algorithm, key, chosen);
    }

    /// <summary>
    /// Authenticates a file, showing progress, unless something else changes first.
    /// </summary>
    /// <param name="algorithm">The hash function to key.</param>
    /// <param name="key">The secret key.</param>
    /// <param name="chosen">The file.</param>
    /// <returns>Returns a task that completes once the file has been authenticated, or the work stopped.</returns>
    private async Task AuthenticateFileAsync(HmacAlgorithmOption algorithm, byte[] key, IBrowserFile chosen)
    {
        CancellationTokenSource cancellation = new();
        this.working = cancellation;
        this.bytesRead = 0;
        this.isWorking = true;

        Progress<long> progress = new(bytes =>
        {
            this.bytesRead = bytes;
            this.StateHasChanged();
        });

        try
        {
            await using Stream stream = chosen.OpenReadStream(HashGenerator.MaximumFileLength, cancellation.Token);
            this.Show(await HmacGenerator.ComputeAsync(algorithm, key, stream, progress, cancellation.Token));
        }
        catch (OperationCanceledException)
        {
            // Why: the file, key, algorithm or page changed; whatever replaced this work shows its own result.
        }
        finally
        {
            if (this.working == cancellation)
                this.isWorking = false;
        }
    }

    /// <summary>
    /// Shows an HMAC in hexadecimal and Base64, or clears both.
    /// </summary>
    /// <param name="mac">The HMAC, or <see langword="null"/> to clear.</param>
    private void Show(byte[]? mac)
    {
        this.hex = mac is null ? string.Empty : Convert.ToHexStringLower(mac);
        this.base64 = mac is null ? string.Empty : Convert.ToBase64String(mac);
    }

    /// <summary>
    /// Stops any reading in progress.
    /// </summary>
    private void StopWorking()
    {
        this.working?.Cancel();
        this.working?.Dispose();
        this.working = null;
        this.isWorking = false;
    }
}
