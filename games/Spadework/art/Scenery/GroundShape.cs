namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>The upper side of a tile. A test compares it with the ground that holds the hero.</summary>
/// <param name="Name">The name that the game has for it.</param>
/// <param name="LeftHeight">The height at the left side, in pixels.</param>
/// <param name="RightHeight">The height at the right side, in pixels.</param>
internal sealed record GroundShape(string Name, int LeftHeight, int RightHeight)
{
    public const int TileSize = 32;

    public static GroundShape Solid { get; } = new("solid", TileSize, TileSize);

    /// <summary>Gets a full tile and all slopes.</summary>
    public static IReadOnlyList<GroundShape> All { get; } =
    [
        Solid,
        new("steepUpRight", 0, TileSize),
        new("steepUpLeft", TileSize, 0),
        new("gentleUpRightLow", 0, TileSize / 2),
        new("gentleUpRightHigh", TileSize / 2, TileSize),
        new("gentleUpLeftLow", TileSize / 2, 0),
        new("gentleUpLeftHigh", TileSize, TileSize / 2),
    ];

    /// <summary>Counts the pixels of ground in a column. A pixel is ground when its middle is below the line of the slope.</summary>
    public int GetHeight(int column)
    {
        float exactHeight = LeftHeight + ((RightHeight - LeftHeight) * (column + 0.5f) / TileSize);
        return (int)MathF.Ceiling(exactHeight - 0.5f);
    }
}
