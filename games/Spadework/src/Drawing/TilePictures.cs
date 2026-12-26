using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Paints one plain square picture for each shape of tile, side by side. The air is see-through.</summary>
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

    /// <summary>Says whether there is anything to see of a shape. Without lines in the air, an empty tile has nothing.</summary>
    public bool IsVisible(TileShape shape)
    {
        return shape != TileShape.Empty || look.GridStrengthInAir > 0f;
    }

    private void PaintShape(Image image, TileShape shape)
    {
        Color ground = ChooseGroundColor(shape);

        for (int fromTop = 0; fromTop < look.Pixels; fromTop++)
        {
            for (int fromLeft = 0; fromLeft < look.Pixels; fromLeft++)
            {
                bool isGrid = fromLeft == 0 || fromTop == 0;
                Color color = IsGround(shape, fromLeft, fromTop)
                    ? Color.Blend(ground, look.Grid, isGrid ? look.GridStrength : 0f)
                    : look.Grid with { Alpha = isGrid ? look.GridStrengthInAir : 0f };
                image.SetPixel(((int)shape * look.Pixels) + fromLeft, fromTop, color);
            }
        }
    }

    private Color ChooseGroundColor(TileShape shape)
    {
        return shape switch
        {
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
