using System.Numerics;

namespace Shvlchck.TileMaps;

/// <summary>
/// A ledge that moves, such as a platform that goes to and fro. Like one of a map, it holds only what comes from above, so it can
/// never push anything into a wall.
/// </summary>
/// <remarks>
/// Give the same list of ledges to every <see cref="TileBox"/> that can stand on them. In each step, call <see cref="MoveTo"/>
/// once for every ledge, also when it rests. For a box that stood on the ground, then call <see cref="TileBox.RideMovingLedge"/>.
/// Move the box, and call <see cref="TileBox.LiftOntoMovingLedge"/> last, unless the box rises.
/// </remarks>
public sealed class MovingLedge
{
    private readonly int width;

    /// <summary>Creates a ledge that rests.</summary>
    /// <param name="upperLeft">Where its upper left corner is, in tiles from the lower left corner of the map.</param>
    /// <param name="width">The width in tiles.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the width is not above 0.</exception>
    public MovingLedge(Vector2 upperLeft, float width)
    {
        if (!(width > 0f && float.IsFinite(width)))
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "The ledge must be wider than 0.");
        }

        NumberCheck.ThrowIfNotFinite(upperLeft, nameof(upperLeft));
        this.width = Subpixels.FromTiles(width);
        Left = PreviousLeft = Subpixels.FromTiles(upperLeft.X);
        Top = PreviousTop = Subpixels.FromTiles(upperLeft.Y);
    }

    /// <summary>Gets the upper left corner in tiles.</summary>
    public Vector2 UpperLeft => new(Subpixels.ToTiles(Left), Subpixels.ToTiles(Top));

    /// <summary>Gets where the upper left corner was before the last step, for smooth drawing.</summary>
    public Vector2 PreviousUpperLeft => new(Subpixels.ToTiles(PreviousLeft), Subpixels.ToTiles(PreviousTop));

    /// <summary>Gets the width in tiles.</summary>
    public float Width => Subpixels.ToTiles(width);

    /// <summary>Gets the left side in subpixels.</summary>
    internal int Left { get; private set; }

    /// <summary>Gets the upper side in subpixels.</summary>
    internal int Top { get; private set; }

    /// <summary>Gets where the left side was before the last step, in subpixels.</summary>
    internal int PreviousLeft { get; private set; }

    /// <summary>Gets where the upper side was before the last step, in subpixels.</summary>
    internal int PreviousTop { get; private set; }

    /// <summary>Goes to a place in one step. Call it once in each step, with the same place while the ledge rests.</summary>
    /// <param name="upperLeft">Where the upper left corner is then, in tiles.</param>
    public void MoveTo(Vector2 upperLeft)
    {
        NumberCheck.ThrowIfNotFinite(upperLeft, nameof(upperLeft));
        PreviousLeft = Left;
        PreviousTop = Top;
        Left = Subpixels.FromTiles(upperLeft.X);
        Top = Subpixels.FromTiles(upperLeft.Y);
    }

    /// <summary>Says whether any part of the ledge is between two places at the side, in subpixels.</summary>
    internal bool IsBetween(int left, int right)
    {
        return left < Left + width && right > Left;
    }

    /// <summary>Says the same about where the ledge was before the last step.</summary>
    internal bool WasBetween(int left, int right)
    {
        return left < PreviousLeft + width && right > PreviousLeft;
    }
}
