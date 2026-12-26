using System.Numerics;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>An upright area in which something can be touched, in tiles from the lower left corner of the map.</summary>
internal readonly record struct TouchArea(float Left, float Bottom, float Right, float Top)
{
    /// <summary>Gives the area of something that stands at a place.</summary>
    /// <param name="feet">The middle of its lower side.</param>
    /// <param name="tilesWide">Its width.</param>
    /// <param name="tilesHigh">Its height.</param>
    public static TouchArea At(Vector2 feet, float tilesWide, float tilesHigh)
    {
        return new TouchArea(feet.X - (tilesWide / 2f), feet.Y, feet.X + (tilesWide / 2f), feet.Y + tilesHigh);
    }

    /// <inheritdoc cref="At(Vector2, float, float)"/>
    public static TouchArea At(Vector2 feet, TouchSize size)
    {
        return At(feet, size.TilesWide, size.TilesHigh);
    }

    /// <summary>Says whether two areas share more than an edge.</summary>
    public bool Overlaps(TouchArea other)
    {
        return Left < other.Right && other.Left < Right && Bottom < other.Top && other.Bottom < Top;
    }
}
