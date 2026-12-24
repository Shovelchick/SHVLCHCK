using System.Numerics;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Writes the score, the level and the lives above the field, and messages into it.</summary>
internal sealed class StatusPainter(StatusStyle style, Font font, Field playingField, int levelCount)
{
    private readonly NumberText score = new(style.Score, "{score}");
    private readonly NumberText level = new(style.Level.Replace("{levels}", levelCount.ToString()), "{level}");
    private readonly NumberText lives = new(style.Lives, "{lives}");
    private readonly NumberText levelWon = new(style.LevelWon, "{level}");

    public void Draw(Frame frame, Match match)
    {
        float top = playingField.StatusY + (style.Line.LineHeight / 2f);
        Text line = CreateText(style.Line, DrawLayer.Status);

        frame.Draw(line with
        {
            Content = score.Get(match.Score),
            Position = new Vector3(playingField.Left, top, 0f),
            Alignment = TextAlignment.Left,
        });
        frame.Draw(line with { Content = level.Get(match.LevelIndex + 1), Position = new Vector3(0f, top, 0f) });
        frame.Draw(line with
        {
            Content = lives.Get(match.Lives),
            Position = new Vector3(playingField.Right, top, 0f),
            Alignment = TextAlignment.Right,
        });
    }

    /// <summary>Says how to go on. Without this a new player would not know which button to press.</summary>
    public void DrawMessage(Frame frame, Match match)
    {
        Text message = CreateText(style.Message, DrawLayer.Result) with { WrapWidth = playingField.Width };

        if (match.Phase == MatchPhase.ReadyToLaunch)
        {
            frame.Draw(message with
            {
                Content = style.Ready,
                Position = new Vector3(0f, playingField.Bottom + style.ReadyTop, 0f),
            });
        }
        else if (match.Phase == MatchPhase.LevelWon)
        {
            frame.Draw(message with
            {
                Content = levelWon.Get(match.LevelIndex + 1),
                Position = new Vector3(0f, playingField.MiddleY - style.LevelWonDistance, 0f),
            });
        }
    }

    private Text CreateText(TextStyle textStyle, DrawLayer layer)
    {
        return new Text(font, string.Empty)
        {
            LineHeight = textStyle.LineHeight,
            Color = textStyle.Color,
            Alignment = TextAlignment.Center,
            Layer = (int)layer,
        };
    }
}
