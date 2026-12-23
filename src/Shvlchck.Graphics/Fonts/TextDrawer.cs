using System.Numerics;
using System.Text;

namespace Shvlchck.Graphics.Fonts;

/// <summary>Turns a text into one sprite for each character.</summary>
internal static class TextDrawer
{
    /// <summary>Makes the sprites and gives each one to the frame.</summary>
    /// <param name="frame">The frame to draw on.</param>
    /// <param name="text">The text.</param>
    /// <param name="isOnScreen">True for the screen, where Y points down. False for the world, where it points up.</param>
    public static void Draw(Frame frame, in Text text, bool isOnScreen)
    {
        text.ThrowIfImpossible();
        float down = isOnScreen ? 1f : -1f;
        float top = text.Position.Y;

        foreach (TextLine line in text.GetLines())
        {
            DrawLine(frame, text, line, top, down, isOnScreen);
            top += down * text.LineHeight;
        }
    }

    private static void DrawLine(Frame frame, in Text text, TextLine line, float top, float down, bool isOnScreen)
    {
        float scale = text.Scale;
        float x = text.Position.X + GetShift(text.Alignment, line.Width * scale);

        foreach (Rune rune in text.Content.AsSpan(line.Start, line.Length).EnumerateRunes())
        {
            FontCharacter character = text.Font.GetCharacter(rune);

            if (character.HasPicture)
            {
                Vector2 size = new(character.Width, character.Height);
                Vector2 center = new Vector2(character.Left, character.Top) + (size / 2f);
                Sprite sprite = new(text.Font.Sheet)
                {
                    Region = character.Region,
                    Position = new Vector3(
                        x + (center.X * scale), top + (down * center.Y * scale), text.Position.Z),
                    Size = size * scale,
                    Tint = text.Color,
                    Layer = text.Layer,
                };
                DrawSprite(frame, sprite, isOnScreen);
            }

            x += character.Advance * scale;
        }
    }

    private static void DrawSprite(Frame frame, in Sprite sprite, bool isOnScreen)
    {
        if (isOnScreen)
        {
            frame.DrawOnScreen(sprite);
        }
        else
        {
            frame.Draw(sprite);
        }
    }

    private static float GetShift(TextAlignment alignment, float lineWidth)
    {
        return alignment switch
        {
            TextAlignment.Center => -lineWidth / 2f,
            TextAlignment.Right => -lineWidth,
            _ => 0f,
        };
    }
}
