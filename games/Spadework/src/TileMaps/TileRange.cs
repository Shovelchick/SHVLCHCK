using System.Numerics;

namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>The tiles of a map that touch an area, such as the part of the map on the picture.</summary>
/// <param name="FirstColumn">The first column.</param>
/// <param name="LastColumn">The last column. It is before the first one when there are none.</param>
/// <param name="FirstRow">The lowest row.</param>
/// <param name="LastRow">The highest row. It is below the first one when there are none.</param>
internal readonly record struct TileRange(int FirstColumn, int LastColumn, int FirstRow, int LastRow)
{
    /// <summary>Finds the tiles that an area touches. The area can reach over the edges of the map.</summary>
    /// <param name="map">The map.</param>
    /// <param name="lowerLeft">The lower left corner of the area, in tiles.</param>
    /// <param name="upperRight">The upper right corner of the area, in tiles.</param>
    public static TileRange Find(TileMap map, Vector2 lowerLeft, Vector2 upperRight)
    {
        return new TileRange(
            Math.Max(0, (int)MathF.Floor(lowerLeft.X)),
            Math.Min(map.Columns, (int)MathF.Ceiling(upperRight.X)) - 1,
            Math.Max(0, (int)MathF.Floor(lowerLeft.Y)),
            Math.Min(map.Rows, (int)MathF.Ceiling(upperRight.Y)) - 1);
    }
}
