using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Spreads small pictures over a pattern without letting them touch each other.</summary>
internal static class StampSpreader
{
    /// <summary>When there is no free place left after this many tries, the picture is left out.</summary>
    private const int MostTries = 40;

    /// <summary>The free pixels around each picture.</summary>
    private const int Space = 2;

    /// <returns>The inks by column and row. Rows count from the bottom.</returns>
    public static Ink?[,] Spread(IReadOnlyList<StampArt> stamps, int size, int seed)
    {
        Ink?[,] inks = new Ink?[size, size];
        bool[,] isTaken = new bool[size, size];
        int tries = 0;

        foreach (StampArt stamp in stamps)
        {
            for (int count = 0; count < stamp.Count; count++)
            {
                for (int attempt = 0; attempt < MostTries; attempt++)
                {
                    tries++;
                    int left = (int)(Noise.Get(tries, 21, seed) * size);
                    int top = (int)(Noise.Get(tries, 22, seed) * size);

                    if (IsFree(isTaken, stamp, left, top))
                    {
                        Put(inks, isTaken, stamp, left, top);
                        break;
                    }
                }
            }
        }

        return inks;
    }

    /// <summary>Reads a letter of a picture.</summary>
    /// <returns>The ink, or null for a dot.</returns>
    public static Ink? ReadInk(char letter, string material, string? otherMaterial)
    {
        const string Letters = "ldmL";
        const string Digits = "1234";

        if (Letters.IndexOf(letter) is int tone and >= 0)
        {
            return new Ink(material, (Tone)tone);
        }

        return Digits.IndexOf(letter) is int otherTone and >= 0 && otherMaterial is not null ? new Ink(otherMaterial, (Tone)otherTone) : null;
    }

    private static bool IsFree(bool[,] isTaken, StampArt stamp, int left, int top)
    {
        int size = isTaken.GetLength(0);

        for (int y = -Space; y < stamp.Rows.Count + Space; y++)
        {
            for (int x = -Space; x < stamp.Rows[0].Length + Space; x++)
            {
                if (isTaken[Noise.Repeat(left + x, size), Noise.Repeat(top - y, size)])
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static void Put(Ink?[,] inks, bool[,] isTaken, StampArt stamp, int left, int top)
    {
        int size = isTaken.GetLength(0);

        for (int y = 0; y < stamp.Rows.Count; y++)
        {
            for (int x = 0; x < stamp.Rows[y].Length; x++)
            {
                (int column, int row) = (Noise.Repeat(left + x, size), Noise.Repeat(top - y, size));
                isTaken[column, row] = true;
                inks[column, row] = ReadInk(stamp.Rows[y][x], stamp.Material, stamp.OtherMaterial);
            }
        }
    }
}
