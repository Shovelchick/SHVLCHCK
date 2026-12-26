using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Gives every pixel of an area with a pattern its tone.</summary>
/// <param name="art">The pattern.</param>
/// <param name="shading">The light.</param>
/// <param name="seed">Another seed makes other pieces brighter.</param>
internal sealed class PieceShading(PatternArt art, Shading shading, int seed)
{
    /// <summary>Uneven stones begin again after this many of them, which is more than any picture is wide.</summary>
    private const int StonesInPattern = 64;

    private readonly CellPattern? stones =
        art.Kind == PatternKind.Stones ? new CellPattern(art.Width * art.Height * StonesInPattern, art.Width, art.Height, seed) : null;

    /// <param name="x">How far the pixel is to the right.</param>
    /// <param name="y">How far it is up.</param>
    public Tone GetTone(int x, int y)
    {
        return art.Kind switch
        {
            PatternKind.Shingles => GetShingleTone(x, y),
            PatternKind.Bricks => GetBrickTone(x, y),
            PatternKind.Boards => GetBoardTone(x, y / art.Height, x),
            PatternKind.Planks => GetBoardTone(y, x / art.Height, y),
            PatternKind.Strands => GetStrandTone(x, y),
            _ => GetStoneTone(x, y),
        };
    }

    private Tone GetShingleTone(int x, int y)
    {
        int row = FloorDivide(y, art.Height);
        int inRow = Noise.Repeat(y, art.Height);
        int shifted = x + (Noise.Repeat(row, 2) * (art.Width / 2));
        int column = FloorDivide(shifted, art.Width);
        int inColumn = Noise.Repeat(shifted, art.Width);

        // The lower corners are round, and the row above throws a shadow.
        if (inRow == 0 || inColumn == 0)
        {
            return inRow == 0 ? Tone.Line : Tone.Dark;
        }

        if (inRow == art.Height - 1)
        {
            return Tone.Dark;
        }

        return PickTone(column, row, usual: inRow == 1 ? Tone.Light : Tone.Middle);
    }

    private Tone GetBrickTone(int x, int y)
    {
        int row = FloorDivide(y, art.Height);
        int shifted = x + (Noise.Repeat(row, 2) * (art.Width / 2));

        if (Noise.Repeat(y, art.Height) == 0 || Noise.Repeat(shifted, art.Width) == 0)
        {
            return Tone.Dark;
        }

        return PickTone(FloorDivide(shifted, art.Width), row, Tone.Middle);
    }

    private Tone GetBoardTone(int across, int piece, int place)
    {
        int inBoard = Noise.Repeat(across, art.Width);
        return inBoard == 0 ? Tone.Dark : PickTone(FloorDivide(place, art.Width), piece, Tone.Middle);
    }

    private Tone GetStrandTone(int x, int y)
    {
        int strand = FloorDivide(x, art.Width);
        int shifted = y + (int)(Noise.Get(strand, 51, seed) * art.Height);
        return PickTone(strand, FloorDivide(shifted, art.Height), Tone.Middle);
    }

    private Tone GetStoneTone(int x, int y)
    {
        const float Gap = 1.2f;
        const float Roundness = 0.75f;
        CellPlace place = stones!.Find(x, y);
        float change = (Noise.Get(place.Cell, 52, seed) - 0.5f) * art.Unevenness;
        return place.FromEdge < Gap ? Tone.Line : shading.GetTone(place.FromCenter * Roundness, change);
    }

    private Tone PickTone(int column, int row, Tone usual)
    {
        float number = Noise.Get(column, row, seed);
        return number < art.Unevenness / 2f ? Tone.Dark : number > 1f - (art.Unevenness / 2f) ? Tone.Light : usual;
    }

    private static int FloorDivide(int value, int divisor)
    {
        return (value - Noise.Repeat(value, divisor)) / divisor;
    }
}
