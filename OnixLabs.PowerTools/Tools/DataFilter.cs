namespace OnixLabs.PowerTools.Tools;

/// <summary>
/// Represents the filtering of a data table's rows by what's typed in its filter field.
/// </summary>
internal static class DataFilter
{
    /// <summary>
    /// Determines whether a row matches a filter: every word of the filter appears in one of the row's fields, ignoring case.
    /// </summary>
    /// <param name="filter">The filter as typed.</param>
    /// <param name="fields">The row's fields.</param>
    /// <returns>Returns <see langword="true"/> if the filter is empty or every word of it appears somewhere in the row; otherwise, <see langword="false"/>.</returns>
    public static bool Matches(string filter, params ReadOnlySpan<string> fields)
    {
        foreach (string word in filter.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            bool isFound = false;

            foreach (string field in fields)
                isFound |= field.Contains(word, StringComparison.OrdinalIgnoreCase);

            if (!isFound)
                return false;
        }

        return true;
    }
}
