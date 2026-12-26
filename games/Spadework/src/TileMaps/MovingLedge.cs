using System.Numerics;

namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>A ledge that moves. Like one of a map, it holds only what comes from above, so it can never push anything into a wall.</summary>
/// <remarks>Move it once in every step, also when it rests, and before the boxes that stand on it.</remarks>
internal sealed class MovingLedge
{
    private readonly int width;

    /// <param name="upperLeft">Where its upper left corner is, in tiles from the lower left corner of the map.</param>
    /// <param name="width">The width in tiles.</param>
    public MovingLedge(Vector2 upperLeft, float width)
    {
        if (!(width > 0f && float.IsFinite(width)))
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "The ledge must be wider than 0.");
        }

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
    public int Left { get; private set; }

    /// <summary>Gets the upper side in subpixels.</summary>
    public int Top { get; private set; }

    /// <summary>Gets where the left side was before the last step, in subpixels.</summary>
    public int PreviousLeft { get; private set; }

    /// <summary>Gets where the upper side was before the last step, in subpixels.</summary>
    public int PreviousTop { get; private set; }

    /// <summary>Goes to a place in one step.</summary>
    /// <param name="upperLeft">Where the upper left corner is then, in tiles.</param>
    public void MoveTo(Vector2 upperLeft)
    {
        PreviousLeft = Left;
        PreviousTop = Top;
        Left = Subpixels.FromTiles(upperLeft.X);
        Top = Subpixels.FromTiles(upperLeft.Y);
    }

    /// <summary>Says whether any part of the ledge is between two places at the side, in subpixels.</summary>
    public bool IsBetween(int left, int right)
    {
        return left < Left + width && right > Left;
    }

    /// <summary>Says the same about where the ledge was before the last step.</summary>
    public bool WasBetween(int left, int right)
    {
        return left < PreviousLeft + width && right > PreviousLeft;
    }
}
