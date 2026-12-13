namespace OnixLabs.PowerTools.Tools.Guids;

/// <summary>
/// Represents the generation of GUIDs, in the versions the GUID generator offers.
/// </summary>
internal static class GuidGenerator
{
    /// <summary>
    /// The most GUIDs that can be generated at once.
    /// </summary>
    public const int MaximumCount = 100;

    /// <summary>
    /// Generates GUIDs of the specified version.
    /// </summary>
    /// <param name="version">The version: 4 for random GUIDs, or 7 for GUIDs that sort by the time they were made.</param>
    /// <param name="count">The number of GUIDs to generate, from 1 to <see cref="MaximumCount"/>.</param>
    /// <returns>Returns the GUIDs, in the order they were made.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="version"/> isn't 4 or 7, or <paramref name="count"/> is out of range.</exception>
    public static IReadOnlyList<Guid> Generate(int version, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MaximumCount);

        Func<Guid> create = version switch
        {
            4 => Guid.NewGuid,
            7 => Guid.CreateVersion7,
            _ => throw new ArgumentOutOfRangeException(nameof(version), version, "Only versions 4 and 7 are offered.")
        };

        return [.. Enumerable.Range(0, count).Select(_ => create())];
    }
}
