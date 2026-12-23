using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests;

/// <summary>Compares two pictures, and accepts the tiny differences between graphics cards.</summary>
internal static class PictureComparison
{
    /// <summary>How far each part of a color may be off, where 255 is the whole range.</summary>
    private const float LargestColorDifference = 4f;

    /// <summary>The part of the pixels that may be off by more, because cards round the edges of shapes differently.</summary>
    private const double LargestPartOfOtherPixels = 0.001;

    /// <summary>Returns null when the pictures match, or a sentence about the difference.</summary>
    public static string? DescribeDifference(Image expected, Image actual)
    {
        if (expected.Width != actual.Width || expected.Height != actual.Height)
        {
            return $"The picture is {actual.Width} by {actual.Height} pixels instead of {expected.Width} by {expected.Height}.";
        }

        int otherPixels = CountOtherPixels(expected, actual);
        double partOfOtherPixels = (double)otherPixels / (expected.Width * expected.Height);

        return partOfOtherPixels <= LargestPartOfOtherPixels
            ? null
            : $"{otherPixels} pixels are different, which is {partOfOtherPixels:P2} of the picture.";
    }

    private static int CountOtherPixels(Image expected, Image actual)
    {
        int count = 0;

        for (int y = 0; y < expected.Height; y++)
        {
            for (int x = 0; x < expected.Width; x++)
            {
                if (!IsClose(expected.GetPixel(x, y), actual.GetPixel(x, y)))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static bool IsClose(Color expected, Color actual)
    {
        return IsClose(expected.Red, actual.Red)
            && IsClose(expected.Green, actual.Green)
            && IsClose(expected.Blue, actual.Blue)
            && IsClose(expected.Alpha, actual.Alpha);
    }

    private static bool IsClose(float expected, float actual)
    {
        // Half a step more than the limit, so that rounding does not decide.
        return MathF.Abs(expected - actual) * 255f < LargestColorDifference + 0.5f;
    }
}
