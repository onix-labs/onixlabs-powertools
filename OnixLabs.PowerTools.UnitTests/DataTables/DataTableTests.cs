using OnixLabs.PowerTools.Tools;
using OnixLabs.PowerTools.Tools.Entities;
using OnixLabs.PowerTools.Tools.Http;
using OnixLabs.PowerTools.Tools.Keyboard;
using OnixLabs.PowerTools.Tools.Mime;
using OnixLabs.PowerTools.Tools.Ports;

namespace OnixLabs.PowerTools.UnitTests.DataTables;

/// <summary>
/// Verifies the data tables' data: that it's complete where it claims to be, in order, and free of duplicates.
/// </summary>
public sealed class DataTableTests
{
    /// <summary>
    /// Verifies that a filter matches when every word appears somewhere in a row, ignoring case.
    /// </summary>
    /// <param name="filter">The filter.</param>
    /// <param name="isMatch">Whether it should match the row 404, Not Found.</param>
    [Theory]
    [InlineData("", true)]
    [InlineData("404", true)]
    [InlineData("not found", true)]
    [InlineData("FOUND 40", true)]
    [InlineData("not 500", false)]
    public void Matches_Filter_RequiresEveryWord(string filter, bool isMatch) => Assert.Equal(isMatch, DataFilter.Matches(filter, "404", "Not Found"));

    /// <summary>
    /// Verifies that the HTTP status codes are in order, without duplicates, and include the common ones by their RFC 9110 names.
    /// </summary>
    [Fact]
    public void HttpStatuses_All_AreOrderedAndNamed()
    {
        int[] codes = [.. HttpStatuses.All.Select(status => status.Code)];

        Assert.Equal(codes.Order(), codes);
        Assert.Equal(codes.Length, codes.Distinct().Count());
        Assert.Equal("Content Too Large", HttpStatuses.All.Single(status => status.Code is 413).Name);
        Assert.Equal("4xx Client error", HttpStatuses.All.Single(status => status.Code is 404).Class);
    }

    /// <summary>
    /// Verifies that no file extension is listed under two media types.
    /// </summary>
    [Fact]
    public void MediaTypes_Extensions_AreUnique()
    {
        string[] extensions = [.. MediaTypes.All.SelectMany(type => type.Extensions.Split(' '))];

        Assert.Equal(extensions.Length, extensions.Distinct().Count());
        Assert.All(extensions, extension => Assert.StartsWith(".", extension, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that the ports are in order, without duplicates.
    /// </summary>
    [Fact]
    public void WellKnownPorts_All_AreOrderedAndUnique()
    {
        int[] numbers = [.. WellKnownPorts.All.Select(port => port.Number)];

        Assert.Equal(numbers.Order(), numbers);
        Assert.Equal(numbers.Length, numbers.Distinct().Count());
    }

    /// <summary>
    /// Verifies that the built-in HTML entities are complete, and that single and double code point entities read correctly.
    /// </summary>
    [Fact]
    public void HtmlEntities_All_AreCompleteAndCorrect()
    {
        Dictionary<string, HtmlEntity> entities = HtmlEntities.All.ToDictionary(entity => entity.Name, StringComparer.Ordinal);

        Assert.Equal(2125, entities.Count);
        Assert.Equal("&", entities["amp"].Text);
        Assert.Equal("U+2014", entities["mdash"].Unicode);
        Assert.Equal("&#x2242;&#x338;", entities["NotEqualTilde"].Numeric);
        Assert.NotEqual(entities["Alpha"].Text, entities["alpha"].Text);
    }

    /// <summary>
    /// Verifies that every key code is listed once.
    /// </summary>
    [Fact]
    public void KeyCodes_All_AreUnique() => Assert.Equal(KeyCodes.All.Count, KeyCodes.All.Select(key => key.Code).Distinct().Count());
}
