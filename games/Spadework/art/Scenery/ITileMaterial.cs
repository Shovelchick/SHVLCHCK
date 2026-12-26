using Shvlchck.Games.Spadework.Art.Drawing;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>
/// Knows what every pixel of a kind of ground looks like. The pixels are counted across the whole level, so tiles that stand side by
/// side always fit, whatever their shapes are.
/// </summary>
/// <remarks>Each method gives null where nothing covers what is below. X goes to the right and Y goes up.</remarks>
internal interface ITileMaterial
{
    /// <summary>Gives the inside of the ground.</summary>
    public Ink? GetBody(int x, int y);

    /// <summary>Gives the upper edge.</summary>
    /// <param name="x">The column.</param>
    /// <param name="depth">How many pixels it is straight below the highest pixel of the ground. Below 0 it is in the air.</param>
    public Ink? GetTop(int x, int depth);

    /// <summary>Gives the lower edge.</summary>
    /// <param name="x">The column.</param>
    /// <param name="height">How many pixels it is above the lowest pixel of the ground.</param>
    public Ink? GetBottom(int x, int height);

    /// <summary>Gives a wall.</summary>
    /// <param name="y">The row.</param>
    /// <param name="inside">How many pixels it is from the outermost pixel.</param>
    /// <param name="isRight">Whether it is the right side of the ground.</param>
    public Ink? GetSide(int y, int inside, bool isRight);

    /// <summary>Gives what hangs over the edge where the upper edge ends at a wall.</summary>
    /// <param name="inside">How many pixels it is from the outermost pixel. Below 0 it is in the air.</param>
    /// <param name="depth">How many pixels it is below the highest pixel of the ground.</param>
    public Ink? GetTopEnd(int inside, int depth);

    /// <summary>Gives a corner where two edges of the neighbors meet, while the tile itself has none.</summary>
    /// <param name="fromSide">How many pixels it is from the side.</param>
    /// <param name="fromEnd">How many pixels it is from the top or the bottom.</param>
    public Ink? GetInnerCorner(int fromSide, int fromEnd);
}
