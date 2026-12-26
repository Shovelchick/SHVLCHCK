using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Animation;

/// <summary>The picture with the frames, ready to draw. Dispose it to free the picture.</summary>
/// <param name="entry">The sizes.</param>
/// <param name="image">The picture.</param>
/// <param name="graphics">The graphics card.</param>
internal sealed class AnimationPicture(AnimationSheetEntry entry, Image image, GraphicsDevice graphics) : IDisposable
{
    private readonly SpriteSheet sheet = new(graphics.CreateTexture(image, TextureFilter.Pixelated), entry.PixelsPerUnit);
    private readonly int columns = image.Width / entry.Frame.Width;

    /// <summary>Makes the sprite for a frame.</summary>
    /// <param name="cell">The place of the frame in the picture.</param>
    /// <param name="origin">Where the point between the feet is in the world.</param>
    /// <param name="isMirrored">Whether left and right change places.</param>
    /// <param name="scale">How many times larger than usual it is.</param>
    public Sprite CreateSprite(int cell, Vector2 origin, bool isMirrored, float scale = 1f)
    {
        FrameEntry frame = entry.Frame;
        float unitsPerPixel = scale / entry.PixelsPerUnit;
        float side = isMirrored ? -1f : 1f;
        Vector2 center = origin + (new Vector2(side * ((frame.Width / 2f) - frame.OriginX), frame.OriginY - (frame.Height / 2f)) * unitsPerPixel);

        return new Sprite(sheet)
        {
            Region = new PixelRegion(cell % columns * frame.Width, cell / columns * frame.Height, frame.Width, frame.Height),
            Position = new Vector3(center, 0f),
            Size = new Vector2(side * frame.Width, frame.Height) * unitsPerPixel,
        };
    }

    public void Dispose()
    {
        sheet.Texture.Dispose();
    }
}
