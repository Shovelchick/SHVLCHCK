using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws parts of the game's one picture.</summary>
internal sealed class PartPainter(Texture picture)
{
    // Every part is drawn with a size of its own, so the scale of the sheet is never used.
    private readonly SpriteSheet sheet = new(picture, pixelsPerUnit: 1f);

    public void Draw(Frame frame, PicturePart part, Vector2 center, Vector2 size, Color color, DrawLayer layer)
    {
        frame.Draw(new Sprite(sheet)
        {
            Region = part.Pixels,
            Position = new Vector3(center, 0f),
            Size = size,
            Tint = color,
            Layer = (int)layer,
        });
    }

    /// <summary>Draws on top of the world, in pixels from the top left corner of the screen.</summary>
    public void DrawOnScreen(Frame frame, PicturePart part, Vector2 center, Vector2 size, Color color)
    {
        frame.DrawOnScreen(new Sprite(sheet)
        {
            Region = part.Pixels,
            Position = new Vector3(center, 0f),
            Size = size,
            Tint = color,
        });
    }
}

/// <summary>What covers what in the world. Later layers cover earlier ones.</summary>
internal enum DrawLayer
{
    Field,
    Bricks,
    BrickDetails,
    Walls,
    Ball,
    Status,
    Shade,
    Result,
}
