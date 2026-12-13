namespace OnixLabs.PowerTools.Tools;

/// <summary>
/// Represents the list of tools on the site.
/// </summary>
public static class ToolCatalogue
{
    /// <summary>
    /// Gets the ASCII table.
    /// </summary>
    /// <value>The entry for the ASCII table.</value>
    public static ToolEntry AsciiTable { get; } = new()
    {
        Name = "ASCII table",
        Path = "Ascii-Table",
        Icon = "table",
        Category = "Data tables",
        Summary = "All 256 characters of IBM PC code page 437, in decimal, binary, octal, hexadecimal and Unicode, drawn in the original VGA font."
    };

    /// <summary>
    /// Gets the Unicode lookup tool.
    /// </summary>
    /// <value>The entry for the Unicode lookup tool.</value>
    public static ToolEntry UnicodeLookup { get; } = new()
    {
        Name = "Unicode lookup",
        Path = "Unicode-Lookup",
        Icon = "text-aa",
        Category = "Data tables",
        Summary = "Look up any character's name, category, UTF-8 and UTF-16 bytes, and its escapes for C#, JavaScript, HTML and URLs, or browse code points."
    };

    /// <summary>
    /// Gets the HTML entities tool.
    /// </summary>
    /// <value>The entry for the HTML entities tool.</value>
    public static ToolEntry HtmlEntities { get; } = new()
    {
        Name = "HTML entities",
        Path = "Html-Entities",
        Icon = "code",
        Category = "Data tables",
        Summary = "All 2,125 HTML named character references, from &nbsp; to &mdash;, with their characters, numeric forms and code points."
    };

    /// <summary>
    /// Gets the HTTP status codes tool.
    /// </summary>
    /// <value>The entry for the HTTP status codes tool.</value>
    public static ToolEntry HttpStatusCodes { get; } = new()
    {
        Name = "HTTP status codes",
        Path = "Http-Status-Codes",
        Icon = "globe",
        Category = "Data tables",
        Summary = "Every registered HTTP status code, with its name, what it tells the client, and the RFC that defines it."
    };

    /// <summary>
    /// Gets the MIME types tool.
    /// </summary>
    /// <value>The entry for the MIME types tool.</value>
    public static ToolEntry MimeTypes { get; } = new()
    {
        Name = "MIME types",
        Path = "Mime-Types",
        Icon = "file-code",
        Category = "Data tables",
        Summary = "The media types of the files developers meet most, searchable by extension or type, with notes on the unregistered ones."
    };

    /// <summary>
    /// Gets the well-known ports tool.
    /// </summary>
    /// <value>The entry for the well-known ports tool.</value>
    public static ToolEntry WellKnownPorts { get; } = new()
    {
        Name = "Well-known ports",
        Path = "Well-Known-Ports",
        Icon = "plugs-connected",
        Category = "Data tables",
        Summary = "The network ports of common services, from SSH and HTTPS to PostgreSQL and Redis, with which are only conventions."
    };

    /// <summary>
    /// Gets the keyboard codes tool.
    /// </summary>
    /// <value>The entry for the keyboard codes tool.</value>
    public static ToolEntry KeyboardCodes { get; } = new()
    {
        Name = "Keyboard codes",
        Path = "Keyboard-Codes",
        Icon = "keyboard",
        Category = "Data tables",
        Summary = "Press a key to see its event.key, event.code, location and modifiers, with a reference of every standard key code."
    };

    /// <summary>
    /// Gets the .NET format strings tool.
    /// </summary>
    /// <value>The entry for the .NET format strings tool.</value>
    public static ToolEntry FormatStrings { get; } = new()
    {
        Name = ".NET format strings",
        Path = "Format-Strings",
        Icon = "cursor-text",
        Category = "Data tables",
        Summary = "Every standard .NET numeric and date and time format string, and custom ones, applied live by .NET to values you choose."
    };

    /// <summary>
    /// Gets the sizes and limits tool.
    /// </summary>
    /// <value>The entry for the sizes and limits tool.</value>
    public static ToolEntry SizesAndLimits { get; } = new()
    {
        Name = "Sizes and limits",
        Path = "Sizes-And-Limits",
        Icon = "ruler",
        Category = "Data tables",
        Summary = "Convert between kB and KiB and every other unit, and see the limits of every integer and float type, up to Int512 and Float256.",
        Library = "OnixLabs.Numerics"
    };

    /// <summary>
    /// Gets the GUID generator.
    /// </summary>
    /// <value>The entry for the GUID generator.</value>
    public static ToolEntry GuidGenerator { get; } = new()
    {
        Name = "GUID generator",
        Path = "Guid-Generator",
        Icon = "fingerprint",
        Category = "Generators",
        Summary = "Generate random version 4 GUIDs, or time-ordered version 7 GUIDs, formatted the way your code needs them."
    };

    /// <summary>
    /// Gets the token generator.
    /// </summary>
    /// <value>The entry for the token generator.</value>
    public static ToolEntry TokenGenerator { get; } = new()
    {
        Name = "Token generator",
        Path = "Token-Generator",
        Icon = "key",
        Category = "Generators",
        Summary = "Generate passwords, API keys and other secrets from a cryptographically secure random source, and see how strong they are.",
        Library = "OnixLabs.Security"
    };

    /// <summary>
    /// Gets the base converter.
    /// </summary>
    /// <value>The entry for the base converter.</value>
    public static ToolEntry BaseConverter { get; } = new()
    {
        Name = "Base converter",
        Path = "Base-Converter",
        Icon = "binary",
        Category = "Text encoding",
        Summary = "Convert text and bytes between plain text, Base16, Base32, Base58 and Base64, in every common alphabet.",
        Library = "OnixLabs.Core"
    };

    /// <summary>
    /// Gets the hash generator.
    /// </summary>
    /// <value>The entry for the hash generator.</value>
    public static ToolEntry HashGenerator { get; } = new()
    {
        Name = "Hash generator",
        Path = "Hash-Generator",
        Icon = "hash",
        Category = "Cryptography",
        Summary = "Hash text or a file with SHA-1, SHA-2 or SHA-3, including the SHAKE functions, whose output can be any length.",
        Library = "OnixLabs.Security.Cryptography"
    };

    /// <summary>
    /// Gets the HMAC generator.
    /// </summary>
    /// <value>The entry for the HMAC generator.</value>
    public static ToolEntry HmacGenerator { get; } = new()
    {
        Name = "HMAC generator",
        Path = "Hmac-Generator",
        Icon = "seal-check",
        Category = "Cryptography",
        Summary = "Authenticate text or a file with a secret key, using HMAC with SHA-1, SHA-2 or SHA-3, in hexadecimal and Base64.",
        Library = "OnixLabs.Security.Cryptography"
    };

    /// <summary>
    /// Gets the Merkle tree tool.
    /// </summary>
    /// <value>The entry for the Merkle tree tool.</value>
    public static ToolEntry MerkleTree { get; } = new()
    {
        Name = "Merkle tree",
        Path = "Merkle-Tree",
        Icon = "tree-structure",
        Category = "Cryptography",
        Summary = "Build an RFC 9162 Merkle tree from lines or files, get its root, and produce and check inclusion and consistency proofs.",
        Library = "OnixLabs.Security.Cryptography"
    };

    /// <summary>
    /// Gets the JWK inspector.
    /// </summary>
    /// <value>The entry for the JWK inspector.</value>
    public static ToolEntry JwkInspector { get; } = new()
    {
        Name = "JWK inspector",
        Path = "Jwk-Inspector",
        Icon = "brackets-curly",
        Category = "Cryptography",
        Summary = "Read a public JSON Web Key or PEM key, see what each member means, and get its RFC 7638 thumbprint, JSON and PEM.",
        Library = "OnixLabs.Security.Cryptography"
    };

    /// <summary>
    /// Gets the colour picker.
    /// </summary>
    /// <value>The entry for the colour picker.</value>
    public static ToolEntry ColourPicker { get; } = new()
    {
        Name = "Colour picker",
        Path = "Colour-Picker",
        Icon = "palette",
        Category = "Graphics",
        Summary = "Pick a colour, or set it by hue, saturation and lightness or by red, green and blue, and copy it as CSS."
    };

    /// <summary>
    /// Gets the calculator.
    /// </summary>
    /// <value>The entry for the calculator.</value>
    public static ToolEntry Calculator { get; } = new()
    {
        Name = "Calculator",
        Path = "Calculator",
        Icon = "calculator",
        Category = "Mathematics",
        Summary = "Evaluate expressions with exact BigDecimal arithmetic, or with 256-bit floats to 70 significant digits.",
        Library = "OnixLabs.Numerics"
    };

    /// <summary>
    /// Gets the number inspector.
    /// </summary>
    /// <value>The entry for the number inspector.</value>
    public static ToolEntry NumberInspector { get; } = new()
    {
        Name = "Number inspector",
        Path = "Number-Inspector",
        Icon = "list-numbers",
        Category = "Mathematics",
        Summary = "Split a number into its sign, digits, scale, exponent and precision, and see exactly what decimal, float, double and Float256 store for it.",
        Library = "OnixLabs.Numerics"
    };

    /// <summary>
    /// Gets the ratio calculator.
    /// </summary>
    /// <value>The entry for the ratio calculator.</value>
    public static ToolEntry RatioCalculator { get; } = new()
    {
        Name = "Ratio calculator",
        Path = "Ratio-Calculator",
        Icon = "scales",
        Category = "Mathematics",

        // Why: non-breaking spaces around each colon keep a ratio on one line.
        Summary = "Find the missing term of A : B = C : D, and reduce any ratio to its simplest form, such as 1920 : 1080 to 16 : 9.",
        Library = "OnixLabs.Numerics"
    };

    /// <summary>
    /// Gets every tool, in the order they're listed: by category, as the old onixlabs.io tools menu ordered them.
    /// </summary>
    /// <value>The tools.</value>
    public static IReadOnlyList<ToolEntry> All { get; } =
    [
        AsciiTable, UnicodeLookup, HtmlEntities, HttpStatusCodes, MimeTypes, WellKnownPorts, KeyboardCodes, FormatStrings, SizesAndLimits,
        GuidGenerator, TokenGenerator,
        BaseConverter,
        HashGenerator, HmacGenerator, MerkleTree, JwkInspector,
        ColourPicker,
        Calculator, NumberInspector, RatioCalculator
    ];

    /// <summary>
    /// Gets the categories of tool, in the order the workbench menu lists them, which is the old onixlabs.io tools menu's order.
    /// </summary>
    /// <value>The category names; every tool's <see cref="ToolEntry.Category"/> is one of these.</value>
    public static IReadOnlyList<string> Categories { get; } = ["Data tables", "Generators", "Text encoding", "Cryptography", "Graphics", "Mathematics"];

    /// <summary>
    /// Gets the tool the workbench opens on: the first in the menu.
    /// </summary>
    /// <value>The first tool of the first category.</value>
    public static ToolEntry First => InCategory(Categories[0]).First();

    /// <summary>
    /// Finds the tools in a category.
    /// </summary>
    /// <param name="category">The category's name.</param>
    /// <returns>Returns the category's tools, in the order they're listed.</returns>
    public static IEnumerable<ToolEntry> InCategory(string category) => All.Where(tool => tool.Category == category);
}
