namespace Shvlchck.Core;

/// <summary>How a game is drawn as pixel art.</summary>
public sealed record PixelArtSettings
{
    /// <summary>Gets how many pixels of the game's pictures make one unit of the world.</summary>
    [DataValue(
        "How many pixels of the game's pictures make one unit of the world. 32 suits tiles of 32 by 32 pixels that are one "
            + "unit wide. Each of these pixels covers a whole number of the window's pixels.",
        Minimum = 1,
        Maximum = 1024)]
    public required int PixelsPerUnit { get; init; }
}
