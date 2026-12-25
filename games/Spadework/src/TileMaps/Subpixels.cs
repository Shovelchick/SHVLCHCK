namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>The small whole units in which boxes move through a tile map.</summary>
/// <remarks>
/// Whole numbers have no rounding errors. A box that touches a wall touches it exactly, and a seam between two tiles is at the
/// same place for both of them. When a tile is 32 pixels wide, there are 16 subpixels in each pixel, so nobody sees the steps.
/// </remarks>
internal static class Subpixels
{
    /// <summary>A power of two, so that every subpixel is an exact <see cref="float"/> too.</summary>
    public const int PerTile = 1 << PowerOfTwo;

    private const int PowerOfTwo = 9;

    /// <summary>Finds the column or row of tiles that a place is in.</summary>
    /// <param name="place">The place. One on the line between two tiles is in the tile that begins there.</param>
    public static int GetTile(int place)
    {
        // Unlike a division, this rounds down for negative places too.
        return place >> PowerOfTwo;
    }

    public static int FromTiles(float tiles)
    {
        return (int)MathF.Round(tiles * PerTile);
    }

    public static float ToTiles(int subpixels)
    {
        return subpixels / (float)PerTile;
    }
}
