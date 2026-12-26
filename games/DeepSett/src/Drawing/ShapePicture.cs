using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>The picture of something that stands on the ground, on the graphics card.</summary>
internal sealed class ShapePicture : IDisposable
{
    private readonly SpriteSheet sheet;
    private readonly Vector2 middle;
    private readonly Vector2 size;

    public ShapePicture(ShapesLook look, int pixelsPerTile, GraphicsDevice graphics)
    {
        (Image picture, middle) = ShapePainter.Paint(look, pixelsPerTile);
        sheet = new SpriteSheet(graphics.CreateTexture(picture, TextureFilter.Pixelated), pixelsPerTile);
        size = new Vector2(picture.Width, picture.Height) / pixelsPerTile;
        TilesAround = (int)MathF.Ceiling(MathF.Max(MathF.Abs(middle.X) + (size.X / 2f), MathF.Abs(middle.Y) + (size.Y / 2f)));
    }

    /// <summary>Gets how many tiles around the feet the picture can reach.</summary>
    public int TilesAround { get; }

    /// <param name="frame">The frame.</param>
    /// <param name="feet">Where the feet are, in tiles.</param>
    /// <param name="scale">How many times larger than usual it is.</param>
    /// <param name="layer">What it covers. See <see cref="DrawLayer"/>.</param>
    /// <param name="opacity">How much it covers what is behind it, from 0 to 1.</param>
    public void Draw(Frame frame, Vector2 feet, float scale = 1f, int layer = DrawLayer.Standing, float opacity = 1f)
    {
        frame.Draw(new Sprite(sheet)
        {
            Position = new Vector3(feet + (middle * scale), 0f),
            Size = size * scale,
            Layer = layer,
            Tint = Color.White with { Alpha = opacity },
        });
    }

    /// <summary>Draws it on top of the world, at a place on the screen that no camera changes.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="feet">Where the feet are, in pixels from the upper left corner of the screen.</param>
    /// <param name="tileSize">How many pixels of the screen a tile has.</param>
    public void DrawOnScreen(Frame frame, Vector2 feet, float tileSize)
    {
        frame.DrawOnScreen(new Sprite(sheet)
        {
            Position = new Vector3(feet + (new Vector2(middle.X, -middle.Y) * tileSize), 0f),
            Size = size * tileSize,
            Layer = DrawLayer.Panel,
        });
    }

    public void Dispose()
    {
        sheet.Texture.Dispose();
    }
}
