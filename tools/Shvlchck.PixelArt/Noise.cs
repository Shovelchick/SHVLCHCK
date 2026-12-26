namespace Shvlchck.PixelArt;

/// <summary>Numbers that look random but follow only from a place, so the pictures are the same every time.</summary>
internal static class Noise
{
    /// <summary>Gives a number from 0 up to, but not including, 1.</summary>
    public static float Get(int x, int y, int seed)
    {
        unchecked
        {
            uint mixed = ((uint)x * 374761393u) + ((uint)y * 668265263u) + ((uint)seed * 2246822519u);
            mixed = (mixed ^ (mixed >> 13)) * 1274126177u;
            mixed = (mixed ^ (mixed >> 16)) * 2654435769u;
            mixed ^= mixed >> 15;
            return (mixed & 0xFFFFFF) / (float)0x1000000;
        }
    }

    /// <summary>Gives a number from 0 to 1 that changes softly along a line and repeats after a while.</summary>
    /// <param name="place">The place on the line, in pixels.</param>
    /// <param name="step">How many pixels are between two random numbers.</param>
    /// <param name="length">After how many pixels it repeats. It must be a multiple of the step.</param>
    /// <param name="seed">Another seed gives another line.</param>
    public static float GetSmooth(int place, int step, int length, int seed)
    {
        int steps = length / step;
        int index = Repeat(place, length) / step;
        float share = Repeat(place, length) % step / (float)step;
        float softShare = share * share * (3f - (2f * share));
        return float.Lerp(Get(index, 0, seed), Get((index + 1) % steps, 0, seed), softShare);
    }

    /// <summary>Gives a number from 0 to 1 that changes softly over an area and repeats to the side and upward.</summary>
    /// <param name="x">The column, in pixels.</param>
    /// <param name="y">The row, in pixels.</param>
    /// <param name="step">How many pixels are between two random numbers.</param>
    /// <param name="length">After how many pixels it repeats. It must be a multiple of the step.</param>
    /// <param name="seed">Another seed gives another area.</param>
    public static float GetSmoothArea(int x, int y, int step, int length, int seed)
    {
        int steps = length / step;
        (int column, float right) = FindStep(x);
        (int row, float up) = FindStep(y);
        return float.Lerp(GetInRow(row), GetInRow((row + 1) % steps), up);

        float GetInRow(int inRow)
        {
            return float.Lerp(Get(column, inRow, seed), Get((column + 1) % steps, inRow, seed), right);
        }

        (int Index, float SoftShare) FindStep(int place)
        {
            int inside = Repeat(place, length);
            float share = inside % step / (float)step;
            return (inside / step, share * share * (3f - (2f * share)));
        }
    }

    /// <summary>Gives the rest of a division, which is never below 0.</summary>
    public static int Repeat(int value, int length)
    {
        int rest = value % length;
        return rest < 0 ? rest + length : rest;
    }
}
