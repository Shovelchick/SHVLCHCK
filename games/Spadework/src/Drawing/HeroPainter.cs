using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the hero in the room.</summary>
/// <param name="picture">Her frames. They are larger than the box that touches the ground, so her shovel can reach into a wall.</param>
/// <param name="look">How it shows that nothing can hurt her.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
internal sealed class HeroPainter(AnimationPicture picture, SafeTimeLook look, int stepsPerSecond)
{
    private readonly int stepsPerBlink = Math.Max(1, (int)MathF.Round(look.BlinkSeconds * stepsPerSecond));

    /// <param name="frame">The picture on the screen.</param>
    /// <param name="character">Where she is.</param>
    /// <param name="player">What she does.</param>
    /// <param name="safeStepsLeft">For how many steps nothing can hurt her.</param>
    /// <param name="blend">How far the picture is between the last two steps, or 1 while everything stands still.</param>
    public void Draw(Frame frame, PlatformerCharacter character, AnimationPlayer player, int safeStepsLeft, float blend)
    {
        bool isFaint = safeStepsLeft / stepsPerBlink % 2 == 1;
        // The picture is between the last two steps, so it moves smoothly on a screen that is faster than the steps.
        Vector2 feet = Vector2.Lerp(character.PreviousFeet, character.Feet, blend);
        int cell = player.GetCellBetweenSteps(blend);
        frame.Draw(picture.CreateSprite(cell, feet, isMirrored: !character.FacesRight) with
        {
            Layer = DrawLayer.Character,
            Tint = isFaint ? look.Tint : Color.White,
        });
    }
}
