using OnixLabs.PowerTools.Tools.Guids;

namespace OnixLabs.PowerTools.UnitTests.Guids;

/// <summary>
/// Verifies the GUID generator's formats and versions.
/// </summary>
public sealed class GuidFormatTests
{
    /// <summary>
    /// The GUID the formats are tested with.
    /// </summary>
    private static readonly Guid Sample = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e");

    /// <summary>
    /// Verifies each format option, alone and together, in the order the old site applied them: quotes outside braces, then the comma.
    /// </summary>
    [Fact]
    public void Write_Options_FormatsTheGuid()
    {
        Assert.Equal("0f8fad5b-d9cb-469f-a165-70867728950e", new GuidFormat().Write(Sample));
        Assert.Equal("0f8fad5bd9cb469fa16570867728950e", new GuidFormat { HasHyphens = false }.Write(Sample));
        Assert.Equal(
            "\"{0F8FAD5B-D9CB-469F-A165-70867728950E}\",",
            new GuidFormat { HasBraces = true, HasQuotes = true, HasComma = true, IsUppercase = true }.Write(Sample));
    }

    /// <summary>
    /// Verifies that GUIDs are made in the version asked for.
    /// </summary>
    /// <param name="version">The version.</param>
    [Theory]
    [InlineData(4)]
    [InlineData(7)]
    public void Generate_Version_MakesGuidsOfThatVersion(int version) =>
        Assert.All(GuidGenerator.Generate(version, 10), guid => Assert.Equal(version, guid.Version));
}
