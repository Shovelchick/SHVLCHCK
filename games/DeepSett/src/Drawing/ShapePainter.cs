using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Paints the plain shapes of a thing into one picture, as pixel art.</summary>
internal static class ShapePainter
{
    private static readonly Color Nothing = new(0f, 0f, 0f, 0f);

    /// <param name="look">The shapes.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <returns>The picture, and where its middle is, in tiles from the feet.</returns>
    public static (Image Picture, Vector2 Middle) Paint(ShapesLook look, int pixelsPerTile)
    {
        PixelBox[] boxes = [.. look.Shapes.Select(shape => PixelBox.Of(shape, pixelsPerTile))];
        int left = boxes.Min(box => box.Left);
        int right = boxes.Max(box => box.Right);
        int bottom = boxes.Min(box => box.Bottom);
        int top = boxes.Max(box => box.Top);
        Image picture = new(right - left, top - bottom);

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                // Rows of a picture count from the top, and the shapes from the feet up.
                picture.SetPixel(x, y, FindColor(look.Shapes, boxes, left + x, top - 1 - y));
            }
        }

        return (picture, new Vector2(left + right, bottom + top) / (2f * pixelsPerTile));
    }

    private static Color FindColor(IReadOnlyList<ShapeLook> shapes, PixelBox[] boxes, int x, int y)
    {
        for (int index = shapes.Count - 1; index >= 0; index--)
        {
            if (boxes[index].Contains(x, y, shapes[index].Kind))
            {
                return shapes[index].Color;
            }
        }

        return Nothing;
    }

    /// <summary>The whole pixels around a shape, counted from the feet. The right and the upper side do not belong to it.</summary>
    private readonly record struct PixelBox(int Left, int Right, int Bottom, int Top)
    {
        public static PixelBox Of(ShapeLook shape, int pixelsPerTile)
        {
            int width = ToPixels(shape.Width, pixelsPerTile);
            int height = ToPixels(shape.Height, pixelsPerTile);
            int left = (int)MathF.Round((shape.Right * pixelsPerTile) - (width / 2f));
            int bottom = (int)MathF.Round(shape.Up * pixelsPerTile);
            return new PixelBox(left, left + width, bottom, bottom + height);
        }

        public bool Contains(int x, int y, ShapeKind kind)
        {
            if (x < Left || x >= Right || y < Bottom || y >= Top)
            {
                return false;
            }

            // From -1 at one side to 1 at the other, for the middle of the pixel.
            float acrossWidth = (((2f * (x - Left)) + 1f) / (Right - Left)) - 1f;
            float acrossHeight = (((2f * (y - Bottom)) + 1f) / (Top - Bottom)) - 1f;
            return kind == ShapeKind.Box || (acrossWidth * acrossWidth) + (acrossHeight * acrossHeight) <= 1f;
        }

        private static int ToPixels(float tiles, int pixelsPerTile)
        {
            return Math.Max(1, (int)MathF.Round(tiles * pixelsPerTile));
        }
    }
}
