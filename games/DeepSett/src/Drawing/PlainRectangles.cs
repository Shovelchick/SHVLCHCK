using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws rectangles of one color over the ground.</summary>
/// <param name="plainSquare">One white pixel, one unit large.</param>
internal sealed class PlainRectangles(SpriteSheet plainSquare)
{
    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="lowerLeft">The lower left corner, in tiles.</param>
    /// <param name="size">The width and height, in tiles.</param>
    /// <param name="color">The color.</param>
    /// <param name="layer">What it covers. See <see cref="DrawLayer"/>.</param>
    public void Fill(Frame frame, Vector2 lowerLeft, Vector2 size, Color color, int layer)
    {
        frame.Draw(new Sprite(plainSquare)
        {
            Position = new Vector3(lowerLeft + (size / 2f), 0f),
            Size = size,
            Tint = color,
            Layer = layer,
        });
    }

    /// <summary>Covers the whole screen, on top of the world.</summary>
    public void CoverScreen(Frame frame, Color color)
    {
        Vector2 size = new(frame.ScreenSize.Width, frame.ScreenSize.Height);
        frame.DrawOnScreen(new Sprite(plainSquare)
        {
            Position = new Vector3(size / 2f, 0f),
            Size = size,
            Tint = color,
            Layer = DrawLayer.Shade,
        });
    }
}
