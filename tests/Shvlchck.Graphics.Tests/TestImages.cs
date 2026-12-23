using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

/// <summary>Makes small pictures for tests.</summary>
internal static class TestImages
{
    /// <summary>Makes a picture in which every pixel is different, with every amount of alpha.</summary>
    public static Image CreateVaried(int width, int height)
    {
        Image image = new(width, height);

        for (int index = 0; index < image.Pixels.Length; index++)
        {
            // Multiplying by a prime number spreads the values without needing random numbers.
            image.Pixels[index] = (byte)((index * 73) + (index / 7));
        }

        return image;
    }

    public static Image CreatePlain(int width, int height, Color color)
    {
        Image image = new(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                image.SetPixel(x, y, color);
            }
        }

        return image;
    }
}
