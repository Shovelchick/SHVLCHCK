using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>
/// Draws layers behind the level that move more slowly than it does, so they seem to be far away. Dispose it when the look
/// changes, which frees its pictures.
/// </summary>
internal sealed class BackgroundPainter : IDisposable
{
    /// <summary>A power of two makes every place an exact number, so there is never a gap between two copies of a picture.</summary>
    private const float PlacesPerTile = 1024f;

    private readonly (float Speed, SpriteSheet Sheet)[] layers;

    /// <param name="pictures">The layers, from the farthest one to the nearest.</param>
    /// <param name="pixelsPerTile">How many pixels make one tile.</param>
    /// <param name="graphics">Makes the pictures.</param>
    public BackgroundPainter(IReadOnlyList<BackgroundPicture> pictures, int pixelsPerTile, GraphicsDevice graphics)
    {
        Air = pictures[0].Picture.GetPixel(0, 0);
        layers = [.. pictures.Select(layer => (
            layer.Look.Speed,
            new SpriteSheet(graphics.CreateTexture(layer.Picture, TextureFilter.Pixelated), pixelsPerTile)))];
    }

    /// <summary>Gets the color above the farthest picture, which a high window shows.</summary>
    public Color Air { get; }

    public void Draw(Frame frame, Camera camera)
    {
        Vector2 center = new(camera.Target.X, camera.Target.Y);
        Vector2 viewSize = camera.GetViewSize(frame.ScreenSize);

        foreach ((float speed, SpriteSheet sheet) in layers)
        {
            DrawLayerPicture(frame, speed, sheet, center, viewSize);
        }
    }

    public void Dispose()
    {
        foreach ((_, SpriteSheet sheet) in layers)
        {
            sheet.Texture.Dispose();
        }
    }

    private static void DrawLayerPicture(Frame frame, float speed, SpriteSheet sheet, Vector2 center, Vector2 viewSize)
    {
        Vector2 size = new Vector2(sheet.Texture.Width, sheet.Texture.Height) / sheet.PixelsPerUnit;

        // What moves along with the view seems to stand still. At the bottom of the level, the lower side of the art is at that of the window.
        float partOfViewMovement = 1f - speed;
        float shift = RoundPlace(center.X * partOfViewMovement);
        float bottom = RoundPlace((center.Y - (viewSize.Y / 2f)) * partOfViewMovement);

        // One tile more on each side covers what rounding to whole pixels moves into view.
        float viewLeft = center.X - (viewSize.X / 2f) - 1f;
        float viewRight = center.X + (viewSize.X / 2f) + 1f;
        float firstLeft = shift + (MathF.Floor((viewLeft - shift) / size.X) * size.X);

        for (float left = firstLeft; left < viewRight; left += size.X)
        {
            frame.Draw(new Sprite(sheet)
            {
                Position = new Vector3(left + (size.X / 2f), bottom + (size.Y / 2f), 0f),
                Layer = DrawLayer.Background,
            });
        }
    }

    private static float RoundPlace(float place)
    {
        return MathF.Round(place * PlacesPerTile) / PlacesPerTile;
    }
}
