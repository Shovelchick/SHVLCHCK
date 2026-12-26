using System.Numerics;
using System.Text;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Writes the help or a notice on a panel at the top of the screen, in the window's own pixels.</summary>
/// <param name="look">The colors and sizes.</param>
/// <param name="view">How much of an area should be visible, which decides how large a tile is.</param>
/// <param name="font">The font.</param>
/// <param name="plainSquare">One white pixel, which becomes the panel.</param>
internal sealed class TextPainter(TextsLook look, ViewLook view, Font font, SpriteSheet plainSquare)
{
    private const char Replacement = '?';

    public void DrawHelp(Frame frame, bool isExported)
    {
        Draw(frame, isExported ? look.Help : $"{look.Help}\n{look.DevelopmentHelp}", look.Color);
    }

    /// <summary>Writes lines on the panel.</summary>
    public void DrawLines(Frame frame, params ReadOnlySpan<string> lines)
    {
        Draw(frame, string.Join('\n', lines), look.Color);
    }

    public void DrawNotice(Frame frame, Notice notice)
    {
        Draw(frame, notice.Text, notice.IsMistake ? look.MistakeColor : look.Color);
    }

    private void Draw(Frame frame, string content, Color color)
    {
        ScreenSize screen = frame.ScreenSize;
        float tileSize = MathF.Min(screen.Width / view.TilesWide, screen.Height / view.TilesHigh);
        float margin = look.Margin * tileSize;

        Text text = new(font, KeepDrawable(content))
        {
            Position = new Vector3(screen.Width / 2f, 2f * margin, 0f),
            LineHeight = look.LineHeight * tileSize,
            WrapWidth = screen.Width - (4f * margin),
            Alignment = TextAlignment.Center,
            Color = color,
            Layer = DrawLayer.Text,
        };
        Vector2 size = text.Measure();

        frame.DrawOnScreen(new Sprite(plainSquare)
        {
            Position = text.Position + new Vector3(0f, size.Y / 2f, 0f),
            Size = size + new Vector2(2f * margin),
            Tint = look.Panel,
            Layer = DrawLayer.Panel,
        });
        frame.DrawOnScreen(text);
    }

    /// <summary>A mistake can quote any character of a file, and drawing one that the font does not have is an error.</summary>
    private string KeepDrawable(string text)
    {
        StringBuilder drawable = new();

        foreach (Rune character in text.ReplaceLineEndings("\n").EnumerateRunes())
        {
            string part = character.ToString();
            drawable.Append(font.CanDraw(part) ? part : Replacement);
        }

        return drawable.ToString();
    }
}
