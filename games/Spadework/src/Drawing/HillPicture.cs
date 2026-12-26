using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Paints the plain hills of one background layer. The right edge fits the left one, so copies can stand side by side.</summary>
internal static class HillPicture
{
    /// <param name="layer">The hills.</param>
    /// <param name="pixelsPerTile">How many pixels make one tile.</param>
    public static Image Paint(BackgroundLayerLook layer, int pixelsPerTile)
    {
        int highestTile = (int)MathF.Ceiling(layer.GroundHeight + layer.Hills.Select(hill => hill.TilesHigh).DefaultIfEmpty().Max());
        Image image = new(layer.TilesWide * pixelsPerTile, Math.Max(1, highestTile) * pixelsPerTile);

        for (int x = 0; x < image.Width; x++)
        {
            int height = (int)(FindHeight(layer, (x + 0.5f) / pixelsPerTile) * pixelsPerTile);

            for (int y = image.Height - height; y < image.Height; y++)
            {
                image.SetPixel(x, y, layer.Color);
            }
        }

        return image;
    }

    /// <summary>Finds how high the hills are at a place, in tiles.</summary>
    private static float FindHeight(BackgroundLayerLook layer, float x)
    {
        float highest = 0f;

        foreach (HillLook hill in layer.Hills)
        {
            // A hill at one edge of the picture goes on at the other one.
            float distance = MathF.Abs(x - hill.Middle) % layer.TilesWide;
            distance = MathF.Min(distance, layer.TilesWide - distance);

            float partFromMiddle = distance / (hill.TilesWide / 2f);
            highest = MathF.Max(highest, hill.TilesHigh * (1f - (partFromMiddle * partFromMiddle)));
        }

        return layer.GroundHeight + highest;
    }
}
