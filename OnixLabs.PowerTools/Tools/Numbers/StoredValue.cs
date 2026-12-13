namespace OnixLabs.PowerTools.Tools.Numbers;

/// <summary>
/// Represents what a number type actually stores when it's given a number.
/// </summary>
internal sealed record StoredValue
{
    /// <summary>
    /// Gets the name of the number type.
    /// </summary>
    /// <value>The type's name, such as <c>double</c>.</value>
    public required string TypeName { get; init; }

    /// <summary>
    /// Gets what the type is.
    /// </summary>
    /// <value>A few words, such as <c>64-bit binary float</c>.</value>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the exact value the type stores, or why it can't store the number.
    /// </summary>
    /// <value>Every digit of the stored value, or a reason such as <c>Out of range</c>.</value>
    public required string Value { get; init; }

    /// <summary>
    /// Gets a value indicating whether the type stores the number exactly.
    /// </summary>
    /// <value><see langword="true"/> if the stored value equals the number; <see langword="false"/> if it's an approximation or out of range.</value>
    public required bool IsExact { get; init; }

    /// <summary>
    /// Gets a value indicating whether the type can hold the number at all.
    /// </summary>
    /// <value><see langword="true"/> if the number is within the type's range; otherwise, <see langword="false"/>.</value>
    public required bool IsInRange { get; init; }

    /// <summary>
    /// Gets how far the stored value is from the number.
    /// </summary>
    /// <value>The stored value minus the number, to a few significant digits, or <see langword="null"/> if it's exact or out of range.</value>
    public string? Error { get; init; }
}
