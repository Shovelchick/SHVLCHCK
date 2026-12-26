using System.Numerics;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Loose earth: fine earth with round clods in it. Nothing grows on it, and it has a line all around it.</summary>
/// <param name="art">The sizes.</param>
/// <param name="shading">The light.</param>
/// <param name="seed">Another seed gives other clods.</param>
internal sealed class LooseEarthMaterial(LooseEarthArt art, Shading shading, int seed) : ITileMaterial
{
    private const string LooseEarth = "looseEarth";
    private const int Length = TilesArtFile.PatternSize;

    /// <summary>How many pixels are between two places where the crumbs can reach deeper.</summary>
    private const int CrumbStep = 4;

    private readonly CellPattern clods = new(Length, art.ClodWidth, art.ClodHeight, seed);

    public Ink? GetBody(int x, int y)
    {
        CellPlace place = clods.Find(x, y);

        if (Noise.Get(place.Cell, 4, seed) >= art.VisibleClods)
        {
            // Between the clods the earth is fine, with a few dark crumbs in it.
            float crumb = Noise.Get(Noise.Repeat(x, Length), Noise.Repeat(y, Length), seed + 2);
            return new Ink(LooseEarth, crumb < 0.05f ? Tone.Dark : Tone.Middle);
        }

        if (place.FromEdge < 1.2f)
        {
            return new Ink(LooseEarth, Tone.Dark);
        }

        bool isPebble = Noise.Get(place.Cell, 3, seed) < art.Pebbles;
        return new Ink(isPebble ? "pebble" : LooseEarth, shading.GetTone(place.FromCenter));
    }

    public Ink? GetTop(int x, int depth)
    {
        return depth < 0 ? null : GetEdge(x, depth, Tone.Light);
    }

    public Ink? GetBottom(int x, int height)
    {
        return GetEdge(x, height, Tone.Dark);
    }

    public Ink? GetSide(int y, int inside, bool isRight)
    {
        return GetEdge(y, inside, isRight == shading.IsFromRight ? Tone.Light : Tone.Dark);
    }

    public Ink? GetTopEnd(int inside, int depth)
    {
        return null;
    }

    public Ink? GetInnerCorner(int fromSide, int fromEnd)
    {
        return new Vector2(fromSide + 0.5f, fromEnd + 0.5f).Length() < 1.3f ? new Ink(LooseEarth, Tone.Line) : null;
    }

    private Ink? GetEdge(int place, int inside, Tone tone)
    {
        if (inside == 0)
        {
            return new Ink(LooseEarth, Tone.Line);
        }

        int depth = (int)MathF.Round(Noise.GetSmooth(place, CrumbStep, Length, seed + 1) * art.CrumbDepth);
        return inside <= depth ? new Ink(LooseEarth, tone) : null;
    }
}
