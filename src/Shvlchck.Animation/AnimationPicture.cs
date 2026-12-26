using System.Numerics;
using Shvlchck.Graphics;

namespace Shvlchck.Animation;

/// <summary>The picture of an <see cref="AnimationSheet"/> on the graphics card, ready to draw. Dispose it to free the picture.</summary>
public sealed class AnimationPicture : IDisposable
{
    private readonly AnimationSheetEntry entry;
    private readonly SpriteSheet sheet;
    private readonly int columns;

    /// <summary>Copies the picture to the graphics card. Do this once, such as in <c>Load</c>, and not for each frame.</summary>
    /// <param name="animations">The animations with their picture.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <param name="filter">How the picture looks when it is drawn larger. Pixel art needs the usual value.</param>
    public AnimationPicture(AnimationSheet animations, GraphicsDevice graphics, TextureFilter filter = TextureFilter.Pixelated)
    {
        ArgumentNullException.ThrowIfNull(animations);
        ArgumentNullException.ThrowIfNull(graphics);
        entry = animations.Entry;
        sheet = new SpriteSheet(graphics.CreateTexture(animations.Picture, filter), entry.PixelsPerUnit);
        columns = animations.Picture.Width / entry.Frame.Width;
    }

    /// <summary>Makes the sprite for a frame.</summary>
    /// <param name="cell">The place of the frame in the picture, such as <see cref="AnimationPlayer.Cell"/>.</param>
    /// <param name="origin">Where the point between the feet is in the world.</param>
    /// <param name="isMirrored">Whether left and right change places, such as for a character that looks to the left.</param>
    /// <param name="scale">How many times larger than usual it is.</param>
    /// <returns>The sprite. Change its layer or its color with <c>with</c> when it needs another one.</returns>
    public Sprite CreateSprite(int cell, Vector2 origin, bool isMirrored = false, float scale = 1f)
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

    /// <summary>Frees the picture on the graphics card.</summary>
    public void Dispose()
    {
        sheet.Texture.Dispose();
    }
}
