using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Draws the text on the screen: the course at the top left, the time at the top and messages in the middle.</summary>
internal sealed class Hud
{
    /// <summary>How far the shadow is from its text, as a part of the height of a line.</summary>
    private const float ShadowShare = 0.07f;

    /// <summary>Where the message stands, as a part of the height of the window. The marble is in the middle.</summary>
    private const float MessageShare = 0.2f;

    private readonly HudFile file;
    private readonly Font font;

    public Hud(HudFile file, Font font)
    {
        this.file = file;
        this.font = font;
    }

    public void Draw(Frame frame, CourseSeries series)
    {
        float width = frame.ScreenSize.Width;
        float lineHeight = frame.ScreenSize.Height * file.LineHeight;
        float largeLineHeight = frame.ScreenSize.Height * file.LargeLineHeight;
        float margin = lineHeight / 2f;
        double secondsLeft = series.Attempt.SecondsLeft;

        DrawText(
            frame, ScreenText.GetCourseTitle(series), new Vector2(margin, margin), lineHeight, TextAlignment.Left, file.TextColor);
        DrawText(
            frame,
            ScreenText.FormatTime(secondsLeft),
            new Vector2(width / 2f, margin),
            largeLineHeight,
            TextAlignment.Center,
            secondsLeft <= file.WarningSeconds ? file.WarningColor : file.TextColor);

        ScreenMessage message = ScreenText.GetMessage(series, file);
        float top = frame.ScreenSize.Height * MessageShare;

        if (message.Title is string title)
        {
            DrawText(frame, title, new Vector2(width / 2f, top), largeLineHeight, TextAlignment.Center, file.TextColor);
            top += largeLineHeight;
        }

        if (message.Hint is string hint)
        {
            DrawText(frame, hint, new Vector2(width / 2f, top), lineHeight, TextAlignment.Center, file.TextColor);
        }
    }

    private void DrawText(Frame frame, string content, Vector2 place, float lineHeight, TextAlignment alignment, Color color)
    {
        Text text = new(font, content)
        {
            LineHeight = lineHeight,
            Alignment = alignment,
            Position = new Vector3(place + new Vector2(lineHeight * ShadowShare), 0f),
            Color = file.ShadowColor,
        };
        frame.DrawOnScreen(text);
        frame.DrawOnScreen(text with { Position = new Vector3(place, 0f), Color = color });
    }
}
