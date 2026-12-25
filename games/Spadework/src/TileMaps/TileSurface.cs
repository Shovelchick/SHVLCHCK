namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>The top side of a tile, as its heights above the bottom of the tile at the left and the right.</summary>
/// <param name="LeftHeight">The height at the left side, in subpixels.</param>
/// <param name="RightHeight">The height at the right side, in subpixels.</param>
internal readonly record struct TileSurface(int LeftHeight, int RightHeight)
{
    private const int Full = Subpixels.PerTile;
    private const int Half = Subpixels.PerTile / 2;

    public bool IsSlope => LeftHeight != RightHeight;

    /// <summary>Gives the surface of a shape. That of an empty tile is at its bottom.</summary>
    public static TileSurface Of(TileShape shape)
    {
        return shape switch
        {
            TileShape.Empty => new TileSurface(0, 0),
            TileShape.Solid or TileShape.Ledge => new TileSurface(Full, Full),
            TileShape.SteepUpRight => new TileSurface(0, Full),
            TileShape.SteepUpLeft => new TileSurface(Full, 0),
            TileShape.GentleUpRightLow => new TileSurface(0, Half),
            TileShape.GentleUpRightHigh => new TileSurface(Half, Full),
            TileShape.GentleUpLeftLow => new TileSurface(Half, 0),
            TileShape.GentleUpLeftHigh => new TileSurface(Full, Half),
            _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, "There is no such shape."),
        };
    }

    /// <summary>Finds the height at a place in the tile.</summary>
    /// <param name="fromLeft">How many subpixels the place is from the left side, from 0 to the width of a tile.</param>
    /// <returns>The height in subpixels, rounded up so that nothing on it is ever inside the ground.</returns>
    public int GetHeight(int fromLeft)
    {
        int exactHeightTimesWidth = (LeftHeight * Full) + ((RightHeight - LeftHeight) * fromLeft);
        return (exactHeightTimesWidth + Full - 1) / Full;
    }
}
