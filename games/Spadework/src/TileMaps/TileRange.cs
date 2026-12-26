using System.Numerics;

namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>The tiles that touch an area, such as what the picture shows. Some of them can be outside the map.</summary>
/// <param name="FirstColumn">The first column.</param>
/// <param name="LastColumn">The last column.</param>
/// <param name="FirstRow">The lowest row.</param>
/// <param name="LastRow">The highest row.</param>
internal readonly record struct TileRange(int FirstColumn, int LastColumn, int FirstRow, int LastRow)
{
    /// <summary>Finds the tiles that an area touches.</summary>
    /// <param name="lowerLeft">The lower left corner of the area, in tiles.</param>
    /// <param name="upperRight">The upper right corner of the area, in tiles.</param>
    public static TileRange Find(Vector2 lowerLeft, Vector2 upperRight)
    {
        return new TileRange(
            (int)MathF.Floor(lowerLeft.X),
            (int)MathF.Ceiling(upperRight.X) - 1,
            (int)MathF.Floor(lowerLeft.Y),
            (int)MathF.Ceiling(upperRight.Y) - 1);
    }

    /// <summary>Adds the same number of tiles on every side.</summary>
    public TileRange Grow(int tiles)
    {
        return new TileRange(FirstColumn - tiles, LastColumn + tiles, FirstRow - tiles, LastRow + tiles);
    }
}
