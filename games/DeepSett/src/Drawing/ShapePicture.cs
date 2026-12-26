using System.Numerics;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>The picture of something that stands on the ground, on the graphics card.</summary>
internal sealed class ShapePicture : IDisposable
{
    private readonly SpriteSheet sheet;
    private readonly Vector2 middle;

    public ShapePicture(ShapesLook look, int pixelsPerTile, GraphicsDevice graphics)
    {
        (Image picture, middle) = ShapePainter.Paint(look, pixelsPerTile);
        sheet = new SpriteSheet(graphics.CreateTexture(picture, TextureFilter.Pixelated), pixelsPerTile);
        Vector2 size = new Vector2(picture.Width, picture.Height) / pixelsPerTile;
        TilesAround = (int)MathF.Ceiling(MathF.Max(MathF.Abs(middle.X) + (size.X / 2f), MathF.Abs(middle.Y) + (size.Y / 2f)));
    }

    /// <summary>Gets how many tiles around the feet the picture can reach.</summary>
    public int TilesAround { get; }

    /// <param name="frame">The frame.</param>
    /// <param name="feet">Where the feet are, in tiles.</param>
    public void Draw(Frame frame, Vector2 feet)
    {
        frame.Draw(new Sprite(sheet) { Position = new Vector3(feet + middle, 0f), Layer = DrawLayer.Standing });
    }

    public void Dispose()
    {
        sheet.Texture.Dispose();
    }
}
