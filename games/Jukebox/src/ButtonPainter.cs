using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Jukebox;

/// <summary>Draws the buttons that change the music.</summary>
/// <param name="file">The look of the buttons and their groups.</param>
/// <param name="plainSquare">One white pixel, which becomes every rectangle.</param>
/// <param name="font">The font of the texts.</param>
internal sealed class ButtonPainter(ButtonsFile file, SpriteSheet plainSquare, Font font)
{
    private readonly ButtonLook look = file.Look;

    public void Draw(Frame frame, ButtonPanel panel)
    {
        DrawTitle(frame, file.StateGroup);
        DrawTitle(frame, file.StingerGroup);
        DrawTitle(frame, file.SectionGroup);

        foreach (JukeboxButton button in panel.Buttons)
        {
            DrawButton(frame, button, isChosen: button == panel.Chosen);
        }
    }

    private void DrawTitle(Frame frame, ButtonGroup group)
    {
        frame.Draw(new Text(font, group.Title)
        {
            LineHeight = look.TitleHeight,
            Position = new Vector3(group.Left, group.TitleTop, 0f),
            Color = look.TitleColor,
        });
    }

    private void DrawButton(Frame frame, JukeboxButton button, bool isChosen)
    {
        Vector2 size = new(look.Width, look.Height);

        if (isChosen)
        {
            DrawRectangle(frame, button.Center, size + new Vector2(2f * look.FrameWidth), look.FrameColor);
        }

        DrawRectangle(frame, button.Center, size, ChooseColor(button));
        DrawText(frame, button);
    }

    private Color ChooseColor(JukeboxButton button)
    {
        if (button.IsWaiting())
        {
            return look.WaitingColor;
        }

        return button.IsPlaying() ? look.PlayingColor : look.Color;
    }

    private void DrawRectangle(Frame frame, Vector2 center, Vector2 size, Color color)
    {
        frame.Draw(new Sprite(plainSquare)
        {
            Position = new Vector3(center, 0f),
            Size = size,
            Tint = color,
        });
    }

    private void DrawText(Frame frame, JukeboxButton button)
    {
        Text text = new(font, button.Text)
        {
            LineHeight = look.TextHeight,
            Alignment = TextAlignment.Center,
            Color = look.TextColor,
        };
        float widthInButton = look.Width - (2f * look.TextMargin);
        float height = look.TextHeight * MathF.Min(1f, widthInButton / text.Measure().X);
        frame.Draw(text with
        {
            LineHeight = height,
            Position = new Vector3(button.Center.X, button.Center.Y + (height / 2f), 0f),
        });
    }
}
