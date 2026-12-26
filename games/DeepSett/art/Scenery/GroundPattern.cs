using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Knows what every pixel of a kind of ground looks like. X goes to the right and Y up, and both begin again after the pattern.</summary>
internal sealed class GroundPattern
{
    private readonly GroundArt art;
    private readonly Shading shading;
    private readonly int seed;
    private readonly int size;
    private readonly CellPattern? cells;
    private readonly Ink?[,] stamps;
    private readonly bool[,] isDark;
    private readonly bool[,] isLight;

    /// <param name="art">What it looks like.</param>
    /// <param name="shading">The light.</param>
    /// <param name="seed">Another seed gives other spots.</param>
    /// <param name="size">After how many pixels it begins again.</param>
    public GroundPattern(GroundArt art, Shading shading, int seed, int size = GroundsFile.PatternSize)
    {
        this.art = art;
        this.shading = shading;
        this.seed = seed;
        this.size = size;
        cells = art.Cells is CellsArt cellsArt ? new CellPattern(size, cellsArt.Width, cellsArt.Height, seed) : null;
        stamps = StampSpreader.Spread(art.Stamps, size, seed);
        isDark = FindSpots(art.DarkSpots, seed + 11);
        isLight = FindSpots(art.LightSpots, seed + 12);
    }

    public string Material => art.Material;

    public Ink GetInk(int x, int y)
    {
        return stamps[Noise.Repeat(x, size), Noise.Repeat(y, size)] ?? GetCellInk(x, y) ?? new Ink(art.Material, GetSpotTone(x, y));
    }

    private Ink? GetCellInk(int x, int y)
    {
        if (cells is null || art.Cells is not CellsArt look)
        {
            return null;
        }

        CellPlace place = cells.Find(x, y);

        if (Noise.Get(place.Cell, 4, seed) >= look.Visible)
        {
            return null;
        }

        if (place.FromEdge < look.Gap)
        {
            return new Ink(look.Material, look.GapTone);
        }

        // Every cell is a little brighter or darker than the others, so that they do not look printed.
        float change = (Noise.Get(place.Cell, 5, seed) - 0.5f) * 0.3f;
        return new Ink(look.Material, shading.GetTone(place.FromCenter * look.Roundness, change));
    }

    private Tone GetSpotTone(int x, int y)
    {
        (int column, int row) = (Noise.Repeat(x, size), Noise.Repeat(y, size));
        return isDark[column, row] ? Tone.Dark : isLight[column, row] ? Tone.Light : Tone.Middle;
    }

    /// <summary>Finds the soft spots that cover a share of the whole pattern.</summary>
    private bool[,] FindSpots(float share, int spotSeed)
    {
        float[] sorted = [.. from x in Enumerable.Range(0, size) from y in Enumerable.Range(0, size) orderby GetHeight(x, y) select GetHeight(x, y)];
        int count = (int)(share * sorted.Length);
        bool[,] isInSpot = new bool[size, size];

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                isInSpot[x, y] = count > 0 && GetHeight(x, y) <= sorted[count - 1];
            }
        }

        return isInSpot;

        float GetHeight(int x, int y)
        {
            // The smaller part makes the edge of a spot uneven.
            const float LargeShare = 0.65f;
            return (LargeShare * Noise.GetSmoothArea(x, y, art.SpotSize, size, spotSeed))
                + ((1f - LargeShare) * Noise.GetSmoothArea(x, y, art.SpotSize / 2, size, spotSeed + 50));
        }
    }
}
