using System.Numerics;
using System.Text;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the help, or a notice on a panel in its place.</summary>
/// <param name="look">The words, colors and sizes.</param>
/// <param name="font">The font of all texts.</param>
/// <param name="plainSquare">One white pixel, which becomes the panel.</param>
/// <param name="view">The part of the world that the picture shows.</param>
/// <param name="isExported">Whether players have this game. They get no help for changing the data files.</param>
internal sealed class TextPainter(TextsLook look, Font font, SpriteSheet plainSquare, RoomView view, bool isExported)
{
    private const char Replacement = '?';

    private readonly string help = isExported ? look.Help : $"{look.Help}\n{look.DevelopmentHelp}";

    public void DrawHelp(Frame frame)
    {
        DrawHelp(frame, help);
    }

    public void DrawHelp(Frame frame, string content)
    {
        frame.Draw(CreateText(content, look.HelpColor, look.Margin, DrawLayer.Help));
    }

    public void DrawNotice(Frame frame, Notice notice)
    {
        Color color = notice.IsMistake ? look.MistakeColor : look.NoticeColor;
        Text text = CreateText(KeepDrawable(notice.Text), color, 2f * look.Margin, DrawLayer.Notice);
        Vector2 size = text.Measure();

        frame.Draw(new Sprite(plainSquare)
        {
            Position = text.Position - new Vector3(0f, size.Y / 2f, 0f),
            Size = size + new Vector2(2f * look.Margin),
            Tint = look.Panel,
            Layer = DrawLayer.Panel,
        });
        frame.Draw(text);
    }

    private Text CreateText(string content, Color color, float fromTop, int layer)
    {
        return new Text(font, content)
        {
            Position = new Vector3(view.TopCenter - new Vector2(0f, fromTop), 0f),
            LineHeight = look.LineHeight,
            WrapWidth = view.Width - (4f * look.Margin),
            Alignment = TextAlignment.Center,
            Color = color,
            Layer = layer,
        };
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
