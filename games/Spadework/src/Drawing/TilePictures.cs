using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Paints one plain square picture for each shape of tile, side by side.</summary>
/// <remarks>It uses the same heights as the movement, so what the player sees is exactly what holds the character.</remarks>
/// <param name="look">The colors and sizes.</param>
internal sealed class TilePictures(TilesLook look)
{
    private static readonly TileShape[] Shapes = Enum.GetValues<TileShape>();

    /// <summary>Paints the pictures of all shapes.</summary>
    public Image Paint()
    {
        Image image = new(look.Pixels * Shapes.Length, look.Pixels);

        foreach (TileShape shape in Shapes)
        {
            PaintShape(image, shape);
        }

        return image;
    }

    /// <summary>Finds the part of the image that has the picture of a shape.</summary>
    public PixelRegion GetRegion(TileShape shape)
    {
        return new PixelRegion((int)shape * look.Pixels, 0, look.Pixels, look.Pixels);
    }

    private void PaintShape(Image image, TileShape shape)
    {
        Color ground = ChooseGroundColor(shape);

        for (int fromTop = 0; fromTop < look.Pixels; fromTop++)
        {
            for (int fromLeft = 0; fromLeft < look.Pixels; fromLeft++)
            {
                Color color = IsGround(shape, fromLeft, fromTop) ? ground : look.Air;
                bool isGrid = fromLeft == 0 || fromTop == 0;
                image.SetPixel(
                    ((int)shape * look.Pixels) + fromLeft,
                    fromTop,
                    isGrid ? Color.Blend(color, look.Grid, look.GridStrength) : color);
            }
        }
    }

    private Color ChooseGroundColor(TileShape shape)
    {
        return shape switch
        {
            TileShape.Empty => look.Air,
            TileShape.Solid => look.Solid,
            TileShape.Ledge => look.Ledge,
            _ => look.Slope,
        };
    }

    /// <summary>Says whether the middle of a pixel is in the ground.</summary>
    private bool IsGround(TileShape shape, int fromLeft, int fromTop)
    {
        float middleFromTop = (fromTop + 0.5f) / look.Pixels;

        if (shape == TileShape.Ledge)
        {
            return middleFromTop < look.LedgeThickness;
        }

        int middleFromLeft = Subpixels.FromTiles((fromLeft + 0.5f) / look.Pixels);
        return Subpixels.FromTiles(1f - middleFromTop) < TileSurface.Of(shape).GetHeight(middleFromLeft);
    }
}
