using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>The pictures of the hero on the graphics card, with her shadow on the ground.</summary>
internal sealed class HeroPicture : IDisposable
{
    private readonly HeroAnimations animations;
    private readonly AnimationPicture moving;
    private readonly AnimationPicture actions;
    private readonly ShapePicture shadow;

    public HeroPicture(HeroAnimations animations, ShapesLook shadowLook, int pixelsPerTile, GraphicsDevice graphics)
    {
        this.animations = animations;
        moving = new AnimationPicture(animations.Moving, graphics);
        actions = new AnimationPicture(animations.Actions, graphics);
        shadow = new ShapePicture(shadowLook, pixelsPerTile, graphics);
    }

    /// <param name="frame">The frame.</param>
    /// <param name="motion">The movement, which decides in which sheet the picture is.</param>
    /// <param name="cell">The place of the picture in the sheet.</param>
    /// <param name="ground">The point on the ground between her feet, in tiles.</param>
    /// <param name="scale">How many times larger than usual she is.</param>
    public void Draw(Frame frame, string motion, int cell, Vector2 ground, float scale = 1f)
    {
        AnimationPicture picture = animations.GetSheet(motion) == animations.Actions ? actions : moving;
        shadow.Draw(frame, ground, scale);
        frame.Draw(picture.CreateSprite(cell, ground, isMirrored: false, scale) with { Layer = DrawLayer.Standing });
    }

    public void Dispose()
    {
        moving.Dispose();
        actions.Dispose();
        shadow.Dispose();
    }
}
