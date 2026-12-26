using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Which edges a quarter of a tile has. The game chooses it by looking at the neighbors of the tile.</summary>
/// <remarks>The game counts the same cases in the same order, and a test compares both.</remarks>
internal enum QuarterCase
{
    /// <summary>The same ground is all around.</summary>
    Inside,

    /// <summary>It ends above, or below in a lower quarter.</summary>
    LevelEdge,

    /// <summary>It ends at the side.</summary>
    UprightEdge,

    /// <summary>It ends at the side and above or below.</summary>
    OuterCorner,

    /// <summary>It goes on at the side and above or below, but not between them.</summary>
    InnerCorner,
}

/// <summary>A place near an edge.</summary>
/// <param name="Depth">How many pixels it is inside. Below 0 it is outside.</param>
/// <param name="Outward">The way to the edge, one pixel long. Y goes up.</param>
internal readonly record struct EdgePlace(float Depth, Vector2 Outward);

/// <summary>Finds how far a pixel is from the edge of its ground.</summary>
/// <param name="inset">How far the edge is inside the tile.</param>
/// <param name="unevenness">How far it goes in and out.</param>
/// <param name="roundness">How round the outer corners are.</param>
/// <param name="seed">Another seed gives another edge.</param>
/// <param name="uprightRepeat">After how many pixels an upright edge begins again.</param>
internal sealed class QuarterEdge(
    float inset, float unevenness, float roundness, int seed, int uprightRepeat = GroundsFile.PatternSize)
{
    /// <summary>The width and height of a quarter of a tile.</summary>
    public const int Size = 16;

    /// <summary>How many pixels are between two places where the edge can go in or out.</summary>
    private const int UnevenStep = 8;

    /// <summary>Finds the place of a pixel. X and Y count over the whole pattern, and Y goes up.</summary>
    public EdgePlace Find(QuarterCase quarterCase, int x, int y)
    {
        bool isRight = Noise.Repeat(x, 2 * Size) >= Size;
        bool isUpper = Noise.Repeat(y, 2 * Size) >= Size;
        float fromSide = GetFromOutside(x, isRight);
        float fromEnd = GetFromOutside(y, isUpper);
        Vector2 sideWay = new(isRight ? 1f : -1f, 0f);
        Vector2 endWay = new(0f, isUpper ? 1f : -1f);
        float levelDepth = fromEnd - inset - GetShift(x, isUpper ? 1 : 2, GroundsFile.PatternSize);
        float uprightDepth = fromSide - inset - GetShift(y, isRight ? 3 : 4, uprightRepeat);

        return quarterCase switch
        {
            QuarterCase.LevelEdge => new EdgePlace(levelDepth, endWay),
            QuarterCase.UprightEdge => new EdgePlace(uprightDepth, sideWay),
            QuarterCase.OuterCorner => FindInOuterCorner(uprightDepth, levelDepth, sideWay, endWay),
            QuarterCase.InnerCorner => FindInInnerCorner(uprightDepth, levelDepth, sideWay, endWay),
            _ => new EdgePlace(float.PositiveInfinity, Vector2.UnitY),
        };
    }

    private EdgePlace FindInOuterCorner(float uprightDepth, float levelDepth, Vector2 sideWay, Vector2 endWay)
    {
        if (uprightDepth < roundness && levelDepth < roundness)
        {
            Vector2 toCorner = new(roundness - uprightDepth, roundness - levelDepth);
            float distance = toCorner.Length();
            Vector2 way = ((sideWay * toCorner.X) + (endWay * toCorner.Y)) / distance;
            return new EdgePlace(roundness - distance, way);
        }

        return uprightDepth < levelDepth ? new EdgePlace(uprightDepth, sideWay) : new EdgePlace(levelDepth, endWay);
    }

    private static EdgePlace FindInInnerCorner(float uprightDepth, float levelDepth, Vector2 sideWay, Vector2 endWay)
    {
        // Only what is outside of both edges is outside of the corner.
        Vector2 inside = new(MathF.Max(uprightDepth, 0f), MathF.Max(levelDepth, 0f));
        float distance = inside.Length();
        return distance > 0f
            ? new EdgePlace(distance, ((sideWay * inside.X) + (endWay * inside.Y)) / distance)
            : new EdgePlace(MathF.Max(uprightDepth, levelDepth), Vector2.Normalize(sideWay + endWay));
    }

    /// <summary>Gives how far the middle of a pixel is from the outer side of its tile.</summary>
    private static float GetFromOutside(int place, bool isAtEnd)
    {
        int inQuarter = Noise.Repeat(place, Size);
        return (isAtEnd ? Size - 1 - inQuarter : inQuarter) + 0.5f;
    }

    private float GetShift(int place, int line, int repeat)
    {
        return Noise.GetSmooth(place, UnevenStep, repeat, seed + line) * unevenness;
    }
}
