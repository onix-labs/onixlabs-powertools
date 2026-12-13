using Microsoft.AspNetCore.Components;
using OnixLabs.PowerTools.Tools.Jwk;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the JWK inspector: a public JSON Web Key or PEM key read as it's pasted, with its members, thumbprint, JSON and PEM.
/// </summary>
public sealed partial class JwkInspectorPage : ComponentBase
{
    /// <summary>
    /// What was found in the key, or <see langword="null"/> if it couldn't be read.
    /// </summary>
    private JwkInspection? inspection;

    /// <summary>
    /// Why the key couldn't be read, or <see langword="null"/> if it was.
    /// </summary>
    private string? error;

    /// <summary>
    /// Gets or sets the key as pasted.
    /// </summary>
    /// <value>The key, starting with RFC 8037's example Ed25519 public key.</value>
    private string Input { get; set; } = JwkInspector.Example;

    /// <summary>
    /// Inspects the example key, so the page opens with one.
    /// </summary>
    protected override void OnInitialized() => this.Inspect();

    /// <summary>
    /// Inspects the key as pasted.
    /// </summary>
    private void Inspect() => JwkInspector.TryInspect(this.Input, out this.inspection, out this.error);
}
