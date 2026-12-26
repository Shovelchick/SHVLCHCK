using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>The pictures of an animal or a villager on the graphics card, with the shadow on the ground.</summary>
internal sealed class FigurePicture : IDisposable
{
    private readonly AnimationPicture picture;
    private readonly ShapePicture shadow;

    /// <summary>The same pictures in one color, for somebody who was just hit.</summary>
    private readonly SpriteSheet? hitSheet;

    /// <param name="animations">The animations.</param>
    /// <param name="shadowLook">The shadow.</param>
    /// <param name="hitColor">The color after a hit, or null for somebody whom nobody can hit.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    public FigurePicture(AnimationSheet animations, ShapesLook shadowLook, Color? hitColor, int pixelsPerTile, GraphicsDevice graphics)
    {
        picture = new AnimationPicture(animations, graphics);
        shadow = new ShapePicture(shadowLook, pixelsPerTile, graphics);

        if (hitColor is Color color)
        {
            hitSheet = new SpriteSheet(graphics.CreateTexture(Paint(animations.Picture, color), TextureFilter.Pixelated), pixelsPerTile);
        }
    }

    /// <param name="frame">The frame.</param>
    /// <param name="cell">The place of the picture in the sheet.</param>
    /// <param name="ground">The point on the ground between the feet, in tiles.</param>
    /// <param name="height">How high above the ground it is, in tiles.</param>
    /// <param name="layer">What it covers. See <see cref="DrawLayer"/>.</param>
    /// <param name="opacity">How much it covers what is behind it, from 0 to 1.</param>
    /// <param name="isJustHit">Whether it shows in the color after a hit.</param>
    public void Draw(
        Frame frame, int cell, Vector2 ground, float height = 0f, int layer = DrawLayer.Standing, float opacity = 1f, bool isJustHit = false)
    {
        shadow.Draw(frame, ground, opacity: opacity);
        Sprite sprite = picture.CreateSprite(cell, ground + new Vector2(0f, height)) with { Layer = layer, Tint = Color.White with { Alpha = opacity } };
        frame.Draw(isJustHit && hitSheet is not null ? sprite with { Sheet = hitSheet } : sprite);
    }

    public void Dispose()
    {
        picture.Dispose();
        shadow.Dispose();
        hitSheet?.Texture.Dispose();
    }

    /// <summary>Copies a picture in one color. What can be seen through stays so.</summary>
    private static Image Paint(Image image, Color color)
    {
        Image painted = new(image.Width, image.Height);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                if (image.GetPixel(x, y).Alpha > 0f)
                {
                    painted.SetPixel(x, y, color);
                }
            }
        }

        return painted;
    }
}
