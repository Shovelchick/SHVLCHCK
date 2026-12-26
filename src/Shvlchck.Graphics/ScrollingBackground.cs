using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>One picture of a <see cref="ScrollingBackground"/>.</summary>
/// <param name="Picture">The picture. It is repeated from one side of the level to the other, so its two sides must fit together.</param>
/// <param name="Speed">
/// How fast it moves when the view moves, compared to the level. With 0 it stands still, as if it were very far away, and with 1 it
/// moves like the level itself.
/// </param>
public sealed record BackgroundLayer(Image Picture, float Speed);

/// <summary>
/// Draws pictures behind a flat level that move more slowly than it does, so they seem to be far away. Dispose it to free its
/// pictures.
/// </summary>
/// <remarks>
/// Each picture is repeated to the left and the right, but not upward. When the view is at the bottom of the level, the lower side
/// of every picture is at the bottom of the window. The color <see cref="Air"/> is for the space above them.
/// </remarks>
public sealed class ScrollingBackground : IDisposable
{
    /// <summary>A power of two makes every place an exact number, so there is never a gap between two copies of a picture.</summary>
    private const float PlacesPerUnit = 1024f;

    private readonly (float Speed, SpriteSheet Sheet)[] layers;

    /// <summary>Copies the pictures to the graphics card. Do this once, such as in <c>Load</c>.</summary>
    /// <param name="layers">The pictures, from the farthest one to the nearest.</param>
    /// <param name="pixelsPerUnit">How many pixels of the pictures are as wide as one unit of the world.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <param name="filter">How the pictures look when they are drawn larger. Pixel art needs the usual value.</param>
    /// <exception cref="ArgumentException">Thrown when there is no picture, or a speed is not from 0 to 1.</exception>
    public ScrollingBackground(
        IReadOnlyList<BackgroundLayer> layers,
        float pixelsPerUnit,
        GraphicsDevice graphics,
        TextureFilter filter = TextureFilter.Pixelated)
    {
        ArgumentNullException.ThrowIfNull(layers);
        ArgumentNullException.ThrowIfNull(graphics);
        NumberCheck.ThrowIfNotAboveZero(pixelsPerUnit, nameof(pixelsPerUnit));

        if (layers.Count == 0)
        {
            throw new ArgumentException("A background needs at least one picture.", nameof(layers));
        }

        if (layers.FirstOrDefault(layer => !(layer.Speed is >= 0f and <= 1f)) is BackgroundLayer wrong)
        {
            throw new ArgumentException(
                $"The speed of a layer is {wrong.Speed}, but it must be from 0 for standing still to 1 for moving like the level.",
                nameof(layers));
        }

        Air = layers[0].Picture.GetPixel(0, 0);
        this.layers = [.. layers.Select(layer => (
            layer.Speed, new SpriteSheet(graphics.CreateTexture(layer.Picture, filter), pixelsPerUnit)))];
    }

    /// <summary>
    /// Gets the color of the farthest picture's upper left corner. Begin the frame with it, and it goes on above the pictures in a
    /// high window.
    /// </summary>
    public Color Air { get; }

    /// <summary>Draws all pictures.</summary>
    /// <param name="frame">The frame, which has begun.</param>
    /// <param name="camera">The flat camera of the frame, such as that of a <see cref="LevelCamera"/>.</param>
    /// <param name="layer">The <see cref="Sprite.Layer"/> for them. Use one that is lower than those of everything else.</param>
    public void Draw(Frame frame, Camera camera, int layer)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(camera);
        Vector2 center = new(camera.Target.X, camera.Target.Y);
        Vector2 viewSize = camera.GetViewSize(frame.ScreenSize);

        foreach ((float speed, SpriteSheet sheet) in layers)
        {
            DrawPicture(frame, speed, sheet, center, viewSize, layer);
        }
    }

    /// <summary>Frees the pictures on the graphics card.</summary>
    public void Dispose()
    {
        foreach ((_, SpriteSheet sheet) in layers)
        {
            sheet.Texture.Dispose();
        }
    }

    private static void DrawPicture(Frame frame, float speed, SpriteSheet sheet, Vector2 center, Vector2 viewSize, int layer)
    {
        Vector2 size = new Vector2(sheet.Texture.Width, sheet.Texture.Height) / sheet.PixelsPerUnit;

        // What moves along with the view seems to stand still. At the bottom of the level, the lower side of the art is at that of the window.
        float partOfViewMovement = 1f - speed;
        float shift = RoundPlace(center.X * partOfViewMovement);
        float bottom = RoundPlace((center.Y - (viewSize.Y / 2f)) * partOfViewMovement);

        // One unit more on each side covers what rounding to whole pixels moves into view.
        float viewLeft = center.X - (viewSize.X / 2f) - 1f;
        float viewRight = center.X + (viewSize.X / 2f) + 1f;
        float firstLeft = shift + (MathF.Floor((viewLeft - shift) / size.X) * size.X);

        for (float left = firstLeft; left < viewRight; left += size.X)
        {
            frame.Draw(new Sprite(sheet)
            {
                Position = new Vector3(left + (size.X / 2f), bottom + (size.Y / 2f), 0f),
                Layer = layer,
            });
        }
    }

    private static float RoundPlace(float place)
    {
        return MathF.Round(place * PlacesPerUnit) / PlacesPerUnit;
    }
}
