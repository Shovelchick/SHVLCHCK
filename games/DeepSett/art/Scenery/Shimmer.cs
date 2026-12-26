using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Short level lights on water that grow and shrink, each at its own time.</summary>
internal sealed class Shimmer
{
    private const int Size = GroundsFile.PatternSize;

    private readonly bool[][,] isLight;

    public Shimmer(ShimmerArt art, int seed)
    {
        isLight = [.. Enumerable.Range(0, art.Pictures).Select(_ => new bool[Size, Size])];

        for (int light = 0; light < art.Count; light++)
        {
            int middle = (int)(Noise.Get(light, 31, seed) * Size);
            int row = (int)(Noise.Get(light, 32, seed) * Size);
            float start = Noise.Get(light, 33, seed);
            float longest = art.Length * (0.4f + (0.6f * Noise.Get(light, 34, seed)));

            for (int picture = 0; picture < art.Pictures; picture++)
            {
                float swing = MathF.Sin((((float)picture / art.Pictures) + start) * MathF.Tau);
                int length = (int)MathF.Round(longest * swing);

                for (int x = 0; x < length; x++)
                {
                    isLight[picture][Noise.Repeat(middle - (length / 2) + x, Size), row] = true;
                }
            }
        }
    }

    public bool IsLight(int x, int y, int picture)
    {
        return isLight[picture][Noise.Repeat(x, Size), Noise.Repeat(y, Size)];
    }
}
