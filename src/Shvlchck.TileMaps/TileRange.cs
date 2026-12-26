using System.Numerics;

namespace Shvlchck.TileMaps;

/// <summary>The tiles that touch an area, such as those that the picture shows. Some of them can be outside the map.</summary>
/// <param name="FirstColumn">The first column.</param>
/// <param name="LastColumn">The last column, which belongs to it.</param>
/// <param name="FirstRow">The lowest row.</param>
/// <param name="LastRow">The highest row, which belongs to it.</param>
public readonly record struct TileRange(int FirstColumn, int LastColumn, int FirstRow, int LastRow)
{
    /// <summary>Finds the tiles that an area touches.</summary>
    /// <param name="lowerLeft">The lower left corner of the area, in tiles.</param>
    /// <param name="upperRight">The upper right corner of the area, in tiles.</param>
    /// <returns>The tiles.</returns>
    public static TileRange Find(Vector2 lowerLeft, Vector2 upperRight)
    {
        NumberCheck.ThrowIfNotFinite(lowerLeft, nameof(lowerLeft));
        NumberCheck.ThrowIfNotFinite(upperRight, nameof(upperRight));
        return new TileRange(
            (int)MathF.Floor(lowerLeft.X),
            (int)MathF.Ceiling(upperRight.X) - 1,
            (int)MathF.Floor(lowerLeft.Y),
            (int)MathF.Ceiling(upperRight.Y) - 1);
    }

    /// <summary>Says whether a place is in one of the tiles.</summary>
    /// <param name="place">The place in tiles.</param>
    /// <returns>Whether it is.</returns>
    public bool Contains(Vector2 place)
    {
        return place.X >= FirstColumn && place.X < LastColumn + 1 && place.Y >= FirstRow && place.Y < LastRow + 1;
    }

    /// <summary>Adds the same number of tiles on every side, such as for pictures that are larger than their tile.</summary>
    /// <param name="tiles">How many tiles.</param>
    /// <returns>The larger range.</returns>
    public TileRange Grow(int tiles)
    {
        return new TileRange(FirstColumn - tiles, LastColumn + tiles, FirstRow - tiles, LastRow + tiles);
    }
}
