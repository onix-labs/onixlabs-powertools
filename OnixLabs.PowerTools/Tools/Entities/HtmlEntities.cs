using System.Globalization;
using System.Reflection;

namespace OnixLabs.PowerTools.Tools.Entities;

/// <summary>
/// Represents the HTML5 named character references, read once from the list built into the app by scripts/generate_html_entities.py.
/// </summary>
internal static class HtmlEntities
{
    /// <summary>
    /// The name of the built-in list.
    /// </summary>
    private const string ResourceName = "html-entities.txt";

    /// <summary>
    /// Gets every named character reference, in order of name.
    /// </summary>
    /// <value>The 2,125 entities of the HTML Living Standard.</value>
    public static IReadOnlyList<HtmlEntity> All { get; } = Load();

    /// <summary>
    /// Reads the built-in list, a line per entity: its name, a semicolon, and its code points in hexadecimal, separated by spaces.
    /// </summary>
    /// <returns>Returns the entities.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the list isn't built into the app.</exception>
    private static List<HtmlEntity> Load()
    {
        using Stream stream = typeof(HtmlEntities).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"The {ResourceName} resource is missing from {Assembly.GetExecutingAssembly().GetName().Name}.");
        using StreamReader reader = new(stream);
        List<HtmlEntity> entities = [];

        while (reader.ReadLine() is string line)
        {
            int separator = line.IndexOf(';', StringComparison.Ordinal);

            if (separator < 0)
                continue;

            int[] codePoints = [.. line[(separator + 1)..].Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(hex => int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture))];

            entities.Add(new HtmlEntity(line[..separator], codePoints));
        }

        return entities;
    }
}
