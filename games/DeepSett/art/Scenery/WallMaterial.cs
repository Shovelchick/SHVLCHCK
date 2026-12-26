using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Knows what the upper side and the front of a wall look like. X goes to the right and Y up.</summary>
internal sealed class WallMaterial
{
    /// <summary>How high the front is, which is one tile.</summary>
    public const int FrontHeight = 32;

    private const int Size = GroundsFile.PatternSize;

    private readonly WallArt art;
    private readonly GroundPattern top;
    private readonly GroundPattern front;
    private readonly QuarterEdge edge;
    private readonly int seed;

    /// <param name="art">What it looks like.</param>
    /// <param name="top">The pattern of the upper side.</param>
    /// <param name="front">The pattern of the front.</param>
    /// <param name="seed">Another seed gives other edges.</param>
    public WallMaterial(WallArt art, GroundPattern top, GroundPattern front, int seed)
    {
        this.art = art;
        this.top = top;
        this.front = front;
        this.seed = seed;
        // The sides begin again after each tile, so the front goes on where the upper side ends.
        edge = new QuarterEdge(inset: 0f, art.Unevenness, art.Roundness, seed, uprightRepeat: 2 * QuarterEdge.Size);
    }

    /// <summary>Gives a pixel of the upper side, or null where the wall ends.</summary>
    public Ink? GetTop(QuarterCase quarterCase, int x, int y)
    {
        const float LineWidth = 1f;
        const float RimWidth = 3f;
        const int LipWidth = 2;
        bool isLower = Noise.Repeat(y, 2 * QuarterEdge.Size) < QuarterEdge.Size;

        // The front goes on right below, so there is no gap at the lower edge, and the edge itself catches the light.
        if (isLower && quarterCase is (QuarterCase.LevelEdge or QuarterCase.OuterCorner))
        {
            EdgePlace side = quarterCase == QuarterCase.OuterCorner ? edge.Find(QuarterCase.UprightEdge, x, y) : new EdgePlace(float.PositiveInfinity, default);
            return side.Depth < 0f ? null
                : side.Depth < LineWidth ? new Ink(top.Material, Tone.Line)
                : Noise.Repeat(y, QuarterEdge.Size) < LipWidth ? new Ink(top.Material, Tone.Light)
                : top.GetInk(x, y);
        }

        EdgePlace place = edge.Find(quarterCase, x, y);

        if (place.Depth < 0f)
        {
            return null;
        }

        if (place.Depth < LineWidth)
        {
            return new Ink(top.Material, Tone.Line);
        }

        return place.Depth < RimWidth ? new Ink(top.Material, place.Outward.X > 0.5f ? Tone.Dark : Tone.Light) : top.GetInk(x, y);
    }

    /// <summary>Gives a pixel of the front.</summary>
    /// <param name="isEnd">Whether the wall ends at the outer side of this quarter.</param>
    /// <param name="x">The column of the whole pattern.</param>
    /// <param name="fromTop">How many pixels it is below the upper side.</param>
    public Ink? GetFront(bool isEnd, int x, int fromTop)
    {
        const float LineWidth = 1f;
        const float ShadedWidth = 4f;
        const int FootHeight = 2;
        int y = FrontHeight - 1 - fromTop;

        EdgePlace side = isEnd ? edge.Find(QuarterCase.UprightEdge, x, y) : new EdgePlace(float.PositiveInfinity, default);

        if (side.Depth < 0f)
        {
            return null;
        }

        if (GetFringe(x, fromTop) is Ink hanging)
        {
            return side.Depth < LineWidth ? hanging with { Tone = Tone.Line } : hanging;
        }

        if (side.Depth < LineWidth || y == 0)
        {
            return new Ink(front.Material, Tone.Line);
        }

        Ink ink = front.GetInk(x, y);
        bool isShaded = y <= FootHeight || (side.Depth < ShadedWidth && side.Outward.X > 0f) || IsBelowFringe(x, fromTop);
        return isShaded ? ink.Darken() : ink;
    }

    private Ink? GetFringe(int x, int fromTop)
    {
        if (art.Fringe is not FringeArt fringe || fromTop > GetFringeDepth(fringe, x))
        {
            return null;
        }

        int fromEnd = GetFringeDepth(fringe, x) - fromTop;
        return new Ink(fringe.Material, fromEnd == 0 ? Tone.Line : fromEnd <= 2 ? Tone.Dark : Tone.Middle);
    }

    /// <summary>The upper side throws a narrow shadow on the front.</summary>
    private bool IsBelowFringe(int x, int fromTop)
    {
        const int ShadowHeight = 4;
        int start = art.Fringe is FringeArt fringe ? GetFringeDepth(fringe, x) + 1 : 0;
        return fromTop - start < ShadowHeight;
    }

    private int GetFringeDepth(FringeArt fringe, int x)
    {
        const int StrandWidth = 2;
        const int SoftStep = 8;
        float soft = Noise.GetSmooth(x, SoftStep, Size, seed + 41);
        float strand = Noise.Get(Noise.Repeat(x, Size) / StrandWidth, 42, seed);
        return fringe.Depth + (int)MathF.Round(fringe.Strands * soft * strand);
    }
}
