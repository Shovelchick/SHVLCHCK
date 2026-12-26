using System.Numerics;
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

    private readonly IReadOnlyList<BackgroundLayerLook> layers;
    private readonly SpriteSheet[] pictures;

    /// <param name="layers">The layers, from the farthest one to the nearest.</param>
    /// <param name="pixelsPerTile">How many pixels make one tile.</param>
    /// <param name="graphics">Makes the pictures.</param>
    public BackgroundPainter(IReadOnlyList<BackgroundLayerLook> layers, int pixelsPerTile, GraphicsDevice graphics)
    {
        this.layers = layers;
        pictures = [.. layers.Select(layer => new SpriteSheet(
            graphics.CreateTexture(HillPicture.Paint(layer, pixelsPerTile), TextureFilter.Pixelated), pixelsPerTile))];
    }

    public void Draw(Frame frame, Camera camera)
    {
        Vector2 center = new(camera.Target.X, camera.Target.Y);
        Vector2 viewSize = camera.GetViewSize(frame.ScreenSize);

        for (int index = 0; index < pictures.Length; index++)
        {
            DrawHills(frame, layers[index], pictures[index], center, viewSize);
        }
    }

    public void Dispose()
    {
        foreach (SpriteSheet picture in pictures)
        {
            picture.Texture.Dispose();
        }
    }

    private static void DrawHills(Frame frame, BackgroundLayerLook layer, SpriteSheet picture, Vector2 center, Vector2 viewSize)
    {
        Vector2 size = new Vector2(picture.Texture.Width, picture.Texture.Height) / picture.PixelsPerUnit;

        // What moves along with the view seems to stand still. At the bottom of the level, the hills begin at the picture's edge.
        float partOfViewMovement = 1f - layer.Speed;
        float shift = RoundPlace(center.X * partOfViewMovement);
        float bottom = RoundPlace((center.Y - (viewSize.Y / 2f)) * partOfViewMovement);

        // One tile more on each side covers what rounding to whole pixels moves into view.
        float viewLeft = center.X - (viewSize.X / 2f) - 1f;
        float viewRight = center.X + (viewSize.X / 2f) + 1f;
        float firstLeft = shift + (MathF.Floor((viewLeft - shift) / size.X) * size.X);

        for (float left = firstLeft; left < viewRight; left += size.X)
        {
            frame.Draw(new Sprite(picture)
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
