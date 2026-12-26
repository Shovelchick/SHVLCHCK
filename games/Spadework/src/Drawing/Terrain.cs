using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>What a tile is made of.</summary>
internal enum TileMaterial
{
    Air,
    Ground,
    LooseEarth,
    Ledge,
}

/// <summary>The ground of a level as the picture shows it.</summary>
/// <remarks>
/// A window can be larger than the level. The ground at the sides and at the bottom then goes on outside it, instead of ending
/// where the map does. This is only what the player sees, and holds nobody.
/// </remarks>
/// <param name="map">The tiles.</param>
/// <param name="looseEarth">Which of them are loose earth.</param>
internal readonly struct Terrain(TileMap map, MarkedTiles looseEarth)
{
    /// <param name="level">A level, as it is at the start.</param>
    public Terrain(Level level)
        : this(level.Map, level.LooseEarth)
    {
    }

    public TileShape GetShape(int column, int row)
    {
        TileShape shape = map.GetShape(ClampColumn(column), Math.Max(row, 0));

        if (column >= 0 && column < map.Columns && row >= 0)
        {
            return shape;
        }

        // A slope would look like a saw if it were repeated, so what counts is how high it is where the level ends.
        TileSurface surface = TileSurface.Of(shape);
        int height = column < 0 ? surface.LeftHeight
            : column >= map.Columns ? surface.RightHeight
            : Math.Max(surface.LeftHeight, surface.RightHeight);
        return shape is TileShape.Empty or TileShape.Ledge || height == 0 ? TileShape.Empty : TileShape.Solid;
    }

    public TileMaterial GetMaterial(int column, int row)
    {
        return GetShape(column, row) switch
        {
            TileShape.Empty => TileMaterial.Air,
            TileShape.Ledge => TileMaterial.Ledge,
            _ => looseEarth.Contains(ClampColumn(column), Math.Max(row, 0)) ? TileMaterial.LooseEarth : TileMaterial.Ground,
        };
    }

    /// <summary>Gives how high the ground is at the left side of a tile, in subpixels. Air and ledges have none.</summary>
    public int GetLeftHeight(int column, int row)
    {
        return GetGround(column, row).LeftHeight;
    }

    /// <summary>Gives how high the ground is at the right side of a tile, in subpixels. Air and ledges have none.</summary>
    public int GetRightHeight(int column, int row)
    {
        return GetGround(column, row).RightHeight;
    }

    private TileSurface GetGround(int column, int row)
    {
        TileShape shape = GetShape(column, row);
        return TileSurface.Of(shape == TileShape.Ledge ? TileShape.Empty : shape);
    }

    private int ClampColumn(int column)
    {
        return Math.Clamp(column, 0, map.Columns - 1);
    }
}
