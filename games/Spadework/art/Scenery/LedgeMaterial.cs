using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>A ledge: planks with iron at both ends. It is so thin that everyone sees that there is room below.</summary>
/// <param name="art">The sizes.</param>
/// <param name="seed">Another seed gives other wood.</param>
internal sealed class LedgeMaterial(LedgeArt art, int seed) : ITileMaterial
{
    private const string Plank = "plank";
    private const string Iron = "iron";
    private const int TileSize = 32;
    private const int Length = TilesArtFile.PatternSize;

    public Ink? GetBody(int x, int y)
    {
        int depth = TileSize - 1 - Noise.Repeat(y, TileSize);
        int fromPlankStart = Noise.Repeat(x, art.PlankLength);

        if (depth >= art.Thickness)
        {
            return null;
        }

        if (depth == art.Thickness - 1 || fromPlankStart == 0)
        {
            return new Ink(Plank, Tone.Line);
        }

        if (depth <= 1)
        {
            return new Ink(Plank, Tone.Light);
        }

        bool isNail = depth == 3 && (fromPlankStart == 3 || fromPlankStart == art.PlankLength - 3);
        return isNail ? new Ink(Iron, Tone.Dark) : new Ink(Plank, GetWoodTone(x, depth));
    }

    public Ink? GetTop(int x, int depth)
    {
        return null;
    }

    public Ink? GetBottom(int x, int height)
    {
        return null;
    }

    public Ink? GetSide(int y, int inside, bool isRight)
    {
        int depth = TileSize - 1 - Noise.Repeat(y, TileSize);

        // The iron is a little thicker than the plank.
        if (depth > art.Thickness || inside >= art.IronWidth)
        {
            return null;
        }

        bool isLine = depth == art.Thickness || inside == 0 || inside == art.IronWidth - 1;
        return new Ink(Iron, isLine ? Tone.Line : depth <= 1 ? Tone.Light : depth >= art.Thickness - 2 ? Tone.Dark : Tone.Middle);
    }

    public Ink? GetTopEnd(int inside, int depth)
    {
        return null;
    }

    public Ink? GetInnerCorner(int fromSide, int fromEnd)
    {
        return null;
    }

    private Tone GetWoodTone(int x, int depth)
    {
        bool isGrain = Noise.GetSmooth(x, 16, Length, seed + depth) > 0.62f;
        return isGrain || depth >= art.Thickness - 2 ? Tone.Dark : Tone.Middle;
    }
}
