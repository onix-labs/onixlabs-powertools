namespace OnixLabs.PowerTools.Tools.Ratios;

/// <summary>
/// Specifies which pairs of a proportion's terms are locked together, so that changing one recalculates the other.
/// </summary>
[Flags]
public enum RatioLocks
{
    /// <summary>
    /// No terms are locked together.
    /// </summary>
    None = 0,

    /// <summary>
    /// The antecedents, A and C, are locked together.
    /// </summary>
    Antecedents = 1,

    /// <summary>
    /// The consequents, B and D, are locked together.
    /// </summary>
    Consequents = 2
}
