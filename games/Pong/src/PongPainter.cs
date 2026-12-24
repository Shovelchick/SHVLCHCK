using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Pong;

/// <summary>Draws the field, the match and the texts of each screen. It never changes the game.</summary>
internal sealed class PongPainter(LookFile look, TextsFile texts, RulesFile rules, SpriteSheet parts, Font font)
{
    private const int FieldLayer = 0;
    private const int PieceLayer = 1;
    private const int TextLayer = 2;

    private readonly Camera camera = new();

    public void Draw(Frame frame, Screen screen, Match match)
    {
        frame.Clear(look.Background);
        FitFieldIntoWindow(frame);
        DrawEdges(frame);
        DrawPaddle(frame, match.PlayerPaddle, -rules.PaddleDistance, look.PlayerColor);
        DrawPaddle(frame, match.ComputerPaddle, rules.PaddleDistance, look.ComputerColor);

        switch (screen)
        {
            case Screen.Title:
                DrawTitle(frame);
                break;
            case Screen.Playing:
                DrawCenterLine(frame);
                DrawBall(frame, match.Ball);
                DrawScores(frame, match);
                break;
            case Screen.Paused:
                DrawBall(frame, match.Ball);
                DrawScores(frame, match);
                DrawMessage(frame, texts.Paused, texts.PausedHint);
                break;
            case Screen.Winner:
                DrawScores(frame, match);
                DrawMessage(frame, match.Winner == Side.Player ? texts.PlayerWins : texts.ComputerWins, texts.ResultHint);
                break;
        }
    }

    /// <summary>Shows the whole field in a window of any shape.</summary>
    private void FitFieldIntoWindow(Frame frame)
    {
        float heightForField = rules.FieldHeight + (2f * look.FieldMargin);
        float heightForWidth = (rules.FieldWidth + (2f * look.FieldMargin)) / frame.ScreenSize.AspectRatio;
        camera.ViewHeight = Math.Max(heightForField, heightForWidth);
        frame.UseCamera(camera);
    }

    /// <summary>The lines above and below the field.</summary>
    private void DrawEdges(Frame frame)
    {
        float top = rules.FieldHeight / 2f;

        foreach (float edge in (ReadOnlySpan<float>)[top, -top])
        {
            Vector2 place = new(0f, edge + MathF.CopySign(look.EdgeHeight / 2f, edge));
            DrawPart(frame, look.SquarePart, place, new Vector2(rules.FieldWidth, look.EdgeHeight), look.LineColor, FieldLayer);
        }
    }

    /// <summary>The dashed line in the middle. Only a running match has it, so that it crosses no words.</summary>
    private void DrawCenterLine(Frame frame)
    {
        float step = look.DashHeight + look.DashGap;
        float top = rules.FieldHeight / 2f;

        for (float y = top - (look.DashHeight / 2f); y > -top; y -= step)
        {
            DrawPart(frame, look.SquarePart, new Vector2(0f, y), new Vector2(look.DashWidth, look.DashHeight), look.LineColor, FieldLayer);
        }
    }

    private void DrawPaddle(Frame frame, Paddle paddle, float x, Color color)
    {
        Vector2 place = new(x, float.Lerp(paddle.PreviousY, paddle.Y, frame.Blend));
        DrawPart(frame, look.SquarePart, place, new Vector2(rules.PaddleWidth, rules.PaddleHeight), color, PieceLayer);
    }

    private void DrawBall(Frame frame, Ball ball)
    {
        Vector2 place = new(
            float.Lerp(ball.PreviousX, ball.X, frame.Blend),
            float.Lerp(ball.PreviousY, ball.Y, frame.Blend));
        DrawPart(frame, look.BallPart, place, new Vector2(rules.BallSize), look.BallColor, PieceLayer);
    }

    private void DrawPart(Frame frame, PicturePart part, Vector2 place, Vector2 size, Color color, int layer)
    {
        frame.Draw(new Sprite(parts)
        {
            Region = part.Pixels,
            Position = new Vector3(place, 0f),
            Size = size,
            Tint = color,
            Layer = layer,
        });
    }

    private void DrawTitle(Frame frame)
    {
        DrawText(frame, texts.Title, look.Title, look.TextColor);
        string goal = texts.Goal.Replace("{score}", rules.WinningScore.ToString(System.Globalization.CultureInfo.InvariantCulture));
        DrawText(frame, $"{goal}\n{texts.StartHint}", look.Message, look.TextColor);
        DrawText(frame, texts.ControlsHint, look.Hint, look.HintColor);
    }

    private void DrawScores(Frame frame, Match match)
    {
        DrawText(frame, Number(match.PlayerScore), look.Score with { X = -look.Score.X }, look.PlayerColor);
        DrawText(frame, Number(match.ComputerScore), look.Score, look.ComputerColor);
    }

    private void DrawMessage(Frame frame, string headline, string hint)
    {
        DrawText(frame, headline, look.Headline, look.TextColor);
        DrawText(frame, hint, look.Hint, look.HintColor);
    }

    private void DrawText(Frame frame, string content, TextPlace place, Color color)
    {
        frame.Draw(new Text(font, content)
        {
            LineHeight = place.LineHeight,
            Position = new Vector3(place.X, place.Top, 0f),
            Alignment = TextAlignment.Center,
            Color = color,
            Layer = TextLayer,
        });
    }

    private static string Number(int value)
    {
        return value.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
