using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Drawing;

/// <summary>Looks at the tile in the middle of a small map, and which of its edges show.</summary>
public sealed class TileEdgesTests
{
    [Theory]
    [InlineData("...", ".#.", "...", "Top Bottom Left Right TopLeftEnd TopRightEnd")]
    [InlineData("###", "###", "###", "")]
    [InlineData("...", "###", "###", "Top")]
    [InlineData("###", "###", "...", "Bottom")]
    [InlineData("...", ".##", "###", "Top Left TopLeftEnd")]
    [InlineData("###", ".##", "###", "Left")]
    [InlineData(".##", "###", "###", "UpperLeftCorner")]
    [InlineData("##.", "###", "###", "UpperRightCorner")]
    [InlineData("###", "###", ".##", "LowerLeftCorner")]
    [InlineData("###", "###", "##.", "LowerRightCorner")]
    [InlineData("===", "###", "###", "Top")]
    [InlineData("...", "=#=", "###", "Top Left Right TopLeftEnd TopRightEnd")]
    public void GroundHasAnEdgeWhereItEnds(string above, string middle, string below, string expected)
    {
        AssertEdges(expected, above, middle, below);
    }

    /// <summary>The upper edge follows the line of the ground, so there is no wall between a slope and what it leads to.</summary>
    [Theory]
    [InlineData("...", "rR#", "###", "Top")]
    [InlineData("...", ".d#", "###", "Top")]
    [InlineData("...", "#b.", "###", "Top")]
    [InlineData("...", ".d.", "###", "Top Right")]
    [InlineData("..#", ".d#", "...", "Top Bottom")]
    [InlineData("..d", "d##", "###", "Top")]
    [InlineData(".d#", "d##", "###", "")]
    public void SlopesGoOverIntoTheirNeighbors(string above, string middle, string below, string expected)
    {
        AssertEdges(expected, above, middle, below);
    }

    /// <summary>A player must see exactly what the shovel can dig.</summary>
    [Theory]
    [InlineData("###", "#%#", "###", "Top Bottom Left Right TopLeftEnd TopRightEnd")]
    [InlineData("%%%", "%%%", "%%%", "")]
    [InlineData("###", "%%#", "%%#", "Top Right TopRightEnd")]
    [InlineData("#%%", "%%%", "%%%", "UpperLeftCorner")]
    [InlineData("%%%", "%%%", "%%#", "LowerRightCorner")]
    public void LooseEarthAlsoHasAnEdgeTowardHardGround(string above, string middle, string below, string expected)
    {
        AssertEdges(expected, above, middle, below);
    }

    [Fact]
    public void HardGroundHasNoEdgeTowardLooseEarth()
    {
        AssertEdges("", "%%%", "%#%", "%%%");
    }

    [Theory]
    [InlineData(".=.", "Left Right")]
    [InlineData("===", "")]
    [InlineData("#==", "")]
    [InlineData("d=#", "")]
    [InlineData("b==", "Left")]
    public void ALedgeEndsOnlyInTheAir(string middle, string expected)
    {
        AssertEdges(expected, "...", middle, "...");
    }

    private static void AssertEdges(string expected, params string[] rows)
    {
        TileEdges edges = TileEdges.Find(new Terrain(MapDrawing.ReadLevel(rows)), column: 1, row: 1);

        IEnumerable<string> visible = typeof(TileEdges).GetProperties()
            .Where(property => property.GetValue(edges) is true)
            .Select(property => property.Name);

        Assert.Equal(expected, string.Join(' ', visible));
    }
}
