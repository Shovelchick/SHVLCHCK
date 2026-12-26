namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Mixes two tones with a regular pattern of pixels, as old games did to get more colors.</summary>
internal static class Dithering
{
    private const int Size = 4;

    private static readonly int[,] Order = { { 0, 8, 2, 10 }, { 12, 4, 14, 6 }, { 3, 11, 1, 9 }, { 15, 7, 13, 5 } };

    /// <summary>Says whether a pixel has the second tone.</summary>
    /// <param name="x">The place of the pixel. The pattern repeats after 4 pixels.</param>
    /// <param name="y">The place of the pixel.</param>
    /// <param name="share">How many of the pixels have the second tone, from 0 for none to 1 for all.</param>
    public static bool IsSecond(int x, int y, float share)
    {
        return ((Order[Noise.Repeat(y, Size), Noise.Repeat(x, Size)] + 0.5f) / (Size * Size)) < share;
    }
}
