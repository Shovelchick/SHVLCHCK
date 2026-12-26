using Shvlchck.Core;

namespace Shvlchck.DeepSett.Tests.Art;

/// <summary>
/// A color in the Oklab space, where the distance between two colors is about as large as the difference that people see. Black and white
/// are 1 apart.
/// </summary>
/// <param name="Lightness">From 0 for black to 1 for white.</param>
/// <param name="GreenToRed">Below 0 it is green, and above it is red.</param>
/// <param name="BlueToYellow">Below 0 it is blue, and above it is yellow.</param>
internal readonly record struct OklabColor(double Lightness, double GreenToRed, double BlueToYellow)
{
    public static OklabColor From(Color color)
    {
        (double red, double green, double blue) = (MakeLinear(color.Red), MakeLinear(color.Green), MakeLinear(color.Blue));
        double longWaves = Math.Cbrt((0.4122214708 * red) + (0.5363325363 * green) + (0.0514459929 * blue));
        double middleWaves = Math.Cbrt((0.2119034982 * red) + (0.6806995451 * green) + (0.1073969566 * blue));
        double shortWaves = Math.Cbrt((0.0883024619 * red) + (0.2817188376 * green) + (0.6299787005 * blue));
        return new OklabColor(
            (0.2104542553 * longWaves) + (0.7936177850 * middleWaves) - (0.0040720468 * shortWaves),
            (1.9779984951 * longWaves) - (2.4285922050 * middleWaves) + (0.4505937099 * shortWaves),
            (0.0259040371 * longWaves) + (0.7827717662 * middleWaves) - (0.8086757660 * shortWaves));
    }

    /// <summary>Gives the average of all pixels that are not see-through.</summary>
    public static OklabColor Average(IEnumerable<Color> pixels)
    {
        OklabColor[] colors = [.. pixels.Where(pixel => pixel.Alpha == 1f).Select(From)];
        return new OklabColor(
            colors.Average(color => color.Lightness), colors.Average(color => color.GreenToRed), colors.Average(color => color.BlueToYellow));
    }

    public double GetDistance(OklabColor other)
    {
        (double lightness, double red, double yellow) =
            (Lightness - other.Lightness, GreenToRed - other.GreenToRed, BlueToYellow - other.BlueToYellow);
        return Math.Sqrt((lightness * lightness) + (red * red) + (yellow * yellow));
    }

    private static double MakeLinear(float share)
    {
        return share <= 0.04045f ? share / 12.92 : Math.Pow((share + 0.055) / 1.055, 2.4);
    }
}
