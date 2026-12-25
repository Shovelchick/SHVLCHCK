using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the character as the box that touches the ground, with a face on the side to which it looks.</summary>
/// <param name="look">The colors and the face.</param>
/// <param name="size">The size of the box.</param>
/// <param name="plainSquare">One white pixel, which becomes every rectangle.</param>
internal sealed class CharacterPainter(CharacterLook look, CharacterSize size, SpriteSheet plainSquare)
{
    public void Draw(Frame frame, PlatformerCharacter character)
    {
        Vector2 box = new(size.TilesWide, size.TilesHigh);
        Vector2 face = box * new Vector2(look.FaceWidth, look.FaceHeight);

        // The picture is between the last two steps, so it moves smoothly on a screen that is faster than the steps.
        Vector2 feet = Vector2.Lerp(character.PreviousFeet, character.Feet, frame.Blend);
        Vector2 faceCenter = feet + new Vector2(
            (character.FacesRight ? 1f : -1f) * (box.X - face.X) / 2f,
            (box.Y * (1f - look.FaceTop)) - (face.Y / 2f));

        DrawRectangle(frame, feet + new Vector2(0f, box.Y / 2f), box, look.Body, DrawLayer.Character);
        DrawRectangle(frame, faceCenter, face, look.Face, DrawLayer.Face);
    }

    private void DrawRectangle(Frame frame, Vector2 center, Vector2 rectangleSize, Color color, int layer)
    {
        frame.Draw(new Sprite(plainSquare)
        {
            Position = new Vector3(center, 0f),
            Size = rectangleSize,
            Tint = color,
            Layer = layer,
        });
    }
}
