using System.Numerics;
using System.Text;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the help, or a notice on a panel in its place, at the top of the screen.</summary>
/// <remarks>The texts are drawn in the window's own pixels, so they are sharp and stay where they are while the level moves.</remarks>
/// <param name="look">The words, colors and sizes.</param>
/// <param name="view">How much of the level should be visible, which decides how large a tile is.</param>
/// <param name="font">The font of all texts.</param>
/// <param name="plainSquare">One white pixel, which becomes the panel.</param>
/// <param name="isExported">Whether players have this game. They get no help for changing the data files.</param>
internal sealed class TextPainter(TextsLook look, ViewLook view, Font font, SpriteSheet plainSquare, bool isExported)
{
    private const char Replacement = '?';

    private readonly string help = isExported ? look.Help : $"{look.Help}\n{look.DevelopmentHelp}";

    public void DrawHelp(Frame frame)
    {
        DrawHelp(frame, help);
    }

    public void DrawHelp(Frame frame, string content)
    {
        DrawWithShadow(frame, CreateText(frame.ScreenSize, content, look.HelpColor, look.Margin, DrawLayer.Help));
    }

    private void DrawWithShadow(Frame frame, Text text)
    {
        float shadowDistance = look.HelpShadowDistance * FindTileSize(frame.ScreenSize);

        // The help stands in front of the bright sky as well as in front of dark ground.
        frame.DrawOnScreen(text with
        {
            Position = text.Position + new Vector3(shadowDistance, shadowDistance, 0f),
            Color = look.HelpShadowColor,
            Layer = DrawLayer.HelpShadow,
        });
        frame.DrawOnScreen(text);
    }

    /// <summary>Draws a line at the bottom of the screen. Without words it draws nothing.</summary>
    public void DrawStatus(Frame frame, string content)
    {
        if (content.Length > 0)
        {
            float tilesFromTop = (frame.ScreenSize.Height / FindTileSize(frame.ScreenSize)) - look.LineHeight - look.Margin;
            DrawWithShadow(frame, CreateText(frame.ScreenSize, content, look.HelpColor, tilesFromTop, DrawLayer.Help));
        }
    }

    public void DrawNotice(Frame frame, Notice notice)
    {
        Color color = notice.IsMistake ? look.MistakeColor : look.NoticeColor;
        Text text = CreateText(frame.ScreenSize, KeepDrawable(notice.Text), color, 2f * look.Margin, DrawLayer.Notice);
        Vector2 size = text.Measure();

        frame.DrawOnScreen(new Sprite(plainSquare)
        {
            Position = text.Position + new Vector3(0f, size.Y / 2f, 0f),
            Size = size + new Vector2(2f * look.Margin * FindTileSize(frame.ScreenSize)),
            Tint = look.Panel,
            Layer = DrawLayer.Panel,
        });
        frame.DrawOnScreen(text);
    }

    /// <summary>Finds how many pixels a tile has when exactly the wished part of the level fits on the screen.</summary>
    /// <remarks>The tiles themselves can be a little larger or smaller, because pixel art is enlarged only by whole numbers.</remarks>
    private float FindTileSize(ScreenSize screen)
    {
        return MathF.Min(screen.Width / view.TilesWide, screen.Height / view.TilesHigh);
    }

    private Text CreateText(ScreenSize screen, string content, Color color, float tilesFromTop, int layer)
    {
        float tileSize = FindTileSize(screen);

        return new Text(font, content)
        {
            Position = new Vector3(screen.Width / 2f, tilesFromTop * tileSize, 0f),
            LineHeight = look.LineHeight * tileSize,
            WrapWidth = (view.TilesWide - (4f * look.Margin)) * tileSize,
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
