using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Drawing;

/// <summary>Looks at the ground that a window shows when it is larger than the level.</summary>
public sealed class TerrainTests
{
    private static readonly Level Level = MapDrawing.ReadLevel(
        "=..b",
        "%=.#",
        "r#d%");

    [Theory]
    [InlineData(0, 1, "LooseEarth")]
    [InlineData(1, 1, "Ledge")]
    [InlineData(2, 1, "Air")]
    [InlineData(2, 0, "Ground")]
    public void InsideTheLevelItIsWhatTheMapHas(int column, int row, string expected)
    {
        Assert.Equal(expected, new Terrain(Level).GetMaterial(column, row).ToString());
    }

    /// <summary>Ground goes on to the side, a slope only when it ends high, and a ledge never.</summary>
    [Theory]
    [InlineData(-1, 2, "Air")]
    [InlineData(-5, 1, "LooseEarth")]
    [InlineData(-1, 0, "Air")]
    [InlineData(4, 2, "Air")]
    [InlineData(4, 1, "Ground")]
    [InlineData(9, 0, "LooseEarth")]
    public void TheGroundGoesOnBesideTheLevel(int column, int row, string expected)
    {
        Assert.Equal(expected, new Terrain(Level).GetMaterial(column, row).ToString());
    }

    [Fact]
    public void TheGroundGoesOnBelowTheLevelAndTheAirAboveIt()
    {
        Terrain terrain = new(Level);

        Assert.All(Enumerable.Range(0, 4), column => Assert.Equal(TileShape.Solid, terrain.GetShape(column, -3)));
        Assert.All(Enumerable.Range(-2, 8), column => Assert.Equal(TileShape.Empty, terrain.GetShape(column, 3)));
    }

    /// <summary>Someone who falls into a gap must see that it has no ground.</summary>
    [Fact]
    public void AGapStaysOpenBelowTheLevel()
    {
        Terrain terrain = new(MapDrawing.ReadLevel("#.#"));

        Assert.Equal(TileMaterial.Air, terrain.GetMaterial(1, -4));
    }
}
