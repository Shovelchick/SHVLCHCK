using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Ground that lies on the usual ground and has an edge, such as a path or water.</summary>
internal sealed class LaidGround
{
    /// <summary>How dark the line at the edge is wide, in pixels.</summary>
    private const float LineWidth = 1f;

    private readonly GroundPattern pattern;
    private readonly GroundEdgeArt edgeArt;
    private readonly QuarterEdge edge;
    private readonly Shimmer? shimmer;

    /// <param name="art">What it looks like. It must have an edge.</param>
    /// <param name="shading">The light.</param>
    /// <param name="seed">Another seed gives another edge.</param>
    public LaidGround(GroundArt art, Shading shading, int seed)
    {
        pattern = new GroundPattern(art, shading, seed);
        edgeArt = art.Edge!;
        edge = new QuarterEdge(edgeArt.Inset, edgeArt.Unevenness, edgeArt.Roundness, seed);
        shimmer = art.Shimmer is ShimmerArt shimmerArt ? new Shimmer(shimmerArt, seed) : null;
        Pictures = art.Shimmer?.Pictures ?? 1;
    }

    /// <summary>Gets how many pictures there are until its movement begins again.</summary>
    public int Pictures { get; }

    /// <summary>Gives the ink of a pixel, or null where the usual ground shows. X and Y count over the whole pattern, and Y goes up.</summary>
    public Ink? GetInk(QuarterCase quarterCase, int x, int y, int picture)
    {
        EdgePlace place = edge.Find(quarterCase, x, y);

        if (place.Depth < 0f)
        {
            return null;
        }

        float bankHeight = (edgeArt.Bank?.Height ?? 0f) * MathF.Max(place.Outward.Y, 0f);

        if (place.Depth < bankHeight)
        {
            return GetBankInk(edgeArt.Bank!, place.Depth, bankHeight);
        }

        float depth = place.Depth - bankHeight;

        if (depth < LineWidth)
        {
            return new Ink(pattern.Material, Tone.Line);
        }

        if (depth < LineWidth + edgeArt.Rim)
        {
            return new Ink(pattern.Material, GetRimTone(place));
        }

        return shimmer?.IsLight(x, y, picture) == true ? new Ink(pattern.Material, Tone.Light) : pattern.GetInk(x, y);
    }

    private static Ink GetBankInk(BankArt bank, float depth, float height)
    {
        return new Ink(bank.Material, depth < 1f ? Tone.Light : depth > height - 2f ? Tone.Dark : Tone.Middle);
    }

    /// <summary>The light comes from the upper left. It falls on the upper edge of a mound, and on the lower edge of a hollow.</summary>
    private Tone GetRimTone(EdgePlace place)
    {
        if (shimmer is not null)
        {
            return Tone.Light;
        }

        const float FromLeft = 0.5f;
        bool facesLight = place.Outward.Y - (place.Outward.X * FromLeft) > 0f;
        return facesLight == edgeArt.IsRaised ? Tone.Light : Tone.Dark;
    }
}
