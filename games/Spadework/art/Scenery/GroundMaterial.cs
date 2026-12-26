using System.Numerics;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Hard ground: earth packed with stones, and grass where it meets the air.</summary>
/// <param name="art">The sizes.</param>
/// <param name="shading">The light.</param>
/// <param name="seed">Another seed gives other stones.</param>
internal sealed class GroundMaterial(GroundArt art, Shading shading, int seed) : ITileMaterial
{
    private const string Earth = "earth";
    private const string Grass = "grass";
    private const int Length = TilesArtFile.PatternSize;

    /// <summary>How many pixels are between two places where the grass can hang deeper.</summary>
    private const int FringeStep = 4;

    /// <summary>How much longer the grass is that hangs over an edge.</summary>
    private const int OverhangDepth = 4;

    private readonly CellPattern stones = new(Length, art.StoneWidth, art.StoneHeight, seed);

    public Ink? GetBody(int x, int y)
    {
        CellPlace place = stones.Find(x, y);
        bool isStone = Noise.Get(place.Cell, 3, seed) < art.VisibleStones;

        if (!isStone)
        {
            // Packed earth is calm, with only a few crumbs in it.
            float crumb = Noise.Get(Noise.Repeat(x, Length) / 2, Noise.Repeat(y, Length), seed + 1);
            return new Ink(Earth, crumb < 0.035f ? Tone.Dark : Tone.Middle);
        }

        if (place.FromEdge < 1.6f)
        {
            return new Ink(Earth, Tone.Dark);
        }

        return new Ink("stone", shading.GetTone(place.FromCenter * 0.95f));
    }

    public Ink? GetTop(int x, int depth)
    {
        if (depth < 0)
        {
            int blade = GetBladeHeight(x);
            return -depth <= blade ? new Ink(Grass, -depth == blade ? Tone.Light : Tone.Middle) : null;
        }

        int lowest = GetGrassDepth(x);
        return depth <= lowest
            ? new Ink(Grass, GetGrassTone(x, depth, lowest))
            : GetShadow(x, depth - lowest - 1);
    }

    public Ink? GetBottom(int x, int height)
    {
        return GetWall(x, height, isLit: false);
    }

    public Ink? GetSide(int y, int inside, bool isRight)
    {
        return GetWall(y + (isRight ? Length / 2 : 0), inside, isRight == shading.IsFromRight);
    }

    public Ink? GetTopEnd(int inside, int depth)
    {
        // Seen from the side, the grass is round: it begins lower and ends higher the farther it hangs over.
        int highest = Math.Max(0, -inside - 1);
        int lowest = art.GrassDepth + OverhangDepth - (2 * Math.Abs(inside + 1));

        if (depth < highest || depth > lowest)
        {
            return null;
        }

        return new Ink(Grass, depth == lowest ? Tone.Line : depth == highest ? Tone.Light : depth >= lowest - 2 ? Tone.Dark : Tone.Middle);
    }

    public Ink? GetInnerCorner(int fromSide, int fromEnd)
    {
        float distance = new Vector2(fromSide + 0.5f, fromEnd + 0.5f).Length();
        return distance < 1.3f ? new Ink(Earth, Tone.Line) : distance < art.EdgeThickness ? new Ink(Earth, Tone.Dark) : null;
    }

    private int GetBladeHeight(int x)
    {
        int column = Noise.Repeat(x, Length);
        return Noise.Get(column, 4, seed) < art.Blades ? (int)MathF.Round(Noise.Get(column, 5, seed) * art.BladeHeight) : 0;
    }

    private int GetGrassDepth(int x)
    {
        return art.GrassDepth + (int)MathF.Round(Noise.GetSmooth(x, FringeStep, Length, seed + 2) * art.GrassFringe);
    }

    private Tone GetGrassTone(int x, int depth, int lowest)
    {
        if (depth == 0)
        {
            return Tone.Light;
        }

        if (depth >= lowest - 1)
        {
            return Tone.Dark;
        }

        // The light runs down between the blades here and there.
        return depth <= 2 && Noise.Get(Noise.Repeat(x, Length), 6, seed) < 0.35f ? Tone.Light : Tone.Middle;
    }

    private Ink? GetShadow(int x, int depth)
    {
        if (depth == 0)
        {
            return new Ink(Earth, Tone.Line);
        }

        return depth <= art.ShadowDepth && Dithering.IsSecond(x, depth, 1.2f - (depth / (art.ShadowDepth + 1f)))
            ? new Ink(Earth, Tone.Dark)
            : null;
    }

    private Ink? GetWall(int place, int inside, bool isLit)
    {
        if (inside == 0)
        {
            return new Ink(Earth, Tone.Line);
        }

        int thickness = 1 + (int)MathF.Round(Noise.GetSmooth(place, FringeStep, Length, seed + 3) * (art.EdgeThickness - 1));
        return inside <= thickness ? new Ink(Earth, isLit ? Tone.Light : Tone.Dark) : null;
    }
}
