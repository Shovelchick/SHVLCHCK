using System.Numerics;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the hero in the room.</summary>
/// <param name="picture">Her frames. They are larger than the box that touches the ground, so her shovel can reach into a wall.</param>
internal sealed class HeroPainter(AnimationPicture picture)
{
    /// <param name="frame">The picture on the screen.</param>
    /// <param name="character">Where she is.</param>
    /// <param name="player">What she does.</param>
    public void Draw(Frame frame, PlatformerCharacter character, AnimationPlayer player)
    {
        // The picture is between the last two steps, so it moves smoothly on a screen that is faster than the steps.
        Vector2 feet = Vector2.Lerp(character.PreviousFeet, character.Feet, frame.Blend);
        int cell = player.GetCellBetweenSteps(frame.Blend);
        frame.Draw(picture.CreateSprite(cell, feet, isMirrored: !character.FacesRight) with { Layer = DrawLayer.Character });
    }
}
