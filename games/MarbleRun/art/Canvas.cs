using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Art;

/// <summary>Draws shapes with smooth edges into one square of a picture.</summary>
/// <param name="image">The picture.</param>
/// <param name="left">Where the square begins.</param>
/// <param name="top">Where the square begins.</param>
/// <param name="size">How many pixels wide and high the square is.</param>
internal sealed class Canvas(Image image, int left, int top, int size)
{
    /// <summary>Draws a shape. An edge is as smooth as the part of each pixel that is inside.</summary>
    public void Fill(Shape shape, Color color)
    {
        Paint((point) => Math.Clamp(0.5f - shape(point), 0f, 1f), color);
    }

    /// <summary>Draws a shape with a dark line around it, which makes it easy to see on every ground.</summary>
    public void FillWithOutline(Shape shape, Color color, Color outline, float thickness)
    {
        Fill(point => shape(point) - thickness, outline);
        Fill(shape, color);
    }

    /// <summary>Colors every pixel of the square.</summary>
    /// <param name="getCover">How much of a pixel the color covers, from 0 to 1.</param>
    /// <param name="color">The color.</param>
    public void Paint(Func<Vector2, float> getCover, Color color)
    {
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float cover = getCover(new Vector2(x + 0.5f, y + 0.5f)) * color.Alpha;

                if (cover > 0f)
                {
                    image.SetPixel(left + x, top + y, Cover(image.GetPixel(left + x, top + y), color, cover));
                }
            }
        }
    }

    private static Color Cover(Color below, Color above, float cover)
    {
        float alpha = cover + (below.Alpha * (1f - cover));
        return Color.Blend(below, above, cover / alpha) with { Alpha = alpha };
    }
}
