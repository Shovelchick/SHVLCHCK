using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws the whole game. It only looks at the match and never changes it.</summary>
internal sealed class MatchPainter(LookFile look, Field playingField, Texture picture)
{
    private readonly FieldCamera camera = new(playingField);
    private readonly PartPainter painter = new(picture);
    private readonly StatusPainter statusPainter = new(look, playingField, new PartPainter(picture));

    public void Draw(Frame frame, Match match)
    {
        frame.Clear(match.Level.File.Background);
        frame.UseCamera(camera.Fit(frame.ScreenSize));
        DrawFieldAndWalls(frame);

        foreach (Brick brick in match.Court.Bricks)
        {
            if (!brick.IsBroken)
            {
                DrawBrick(frame, brick);
            }
        }

        DrawPaddleAndBall(frame, match);
        statusPainter.Draw(frame, match);
        DrawResult(frame, match.Phase);
    }

    private void DrawFieldAndWalls(Frame frame)
    {
        float middleY = (playingField.Top + playingField.Bottom) / 2f;
        float height = playingField.Top - playingField.Bottom;
        float sideX = playingField.Right + (playingField.WallThickness / 2f);
        DrawPlain(frame, new Vector2(0f, middleY), new Vector2(playingField.Width, height), look.Colors.Field, DrawLayer.Field);

        Vector2 sideSize = new(playingField.WallThickness, height);
        DrawPlain(frame, new Vector2(-sideX, middleY), sideSize, look.Colors.Walls, DrawLayer.Walls);
        DrawPlain(frame, new Vector2(sideX, middleY), sideSize, look.Colors.Walls, DrawLayer.Walls);
        DrawPlain(
            frame,
            new Vector2(0f, playingField.Top + (playingField.WallThickness / 2f)),
            new Vector2(playingField.Width + (2f * playingField.WallThickness), playingField.WallThickness),
            look.Colors.Walls,
            DrawLayer.Walls);
    }

    private void DrawBrick(Frame frame, Brick brick)
    {
        Box box = brick.Box.Grow(-look.Sizes.BrickGap / 2f);
        painter.Draw(frame, look.Parts.Brick, box.Center, box.Size, brick.Type.Color, DrawLayer.Bricks);

        if (brick.Type.Hits > 1)
        {
            DrawBrickDetail(frame, look.Parts.ToughFrame, box);
        }

        if (brick.HitsLeft < brick.Type.Hits)
        {
            DrawBrickDetail(frame, brick.HitsLeft == 1 ? look.Parts.LargeCracks : look.Parts.SmallCracks, box);
        }
    }

    private void DrawBrickDetail(Frame frame, PicturePart part, Box box)
    {
        painter.Draw(frame, part, box.Center, box.Size, look.Colors.BrickDetails, DrawLayer.BrickDetails);
    }

    private void DrawPaddleAndBall(Frame frame, Match match)
    {
        Paddle paddle = match.Court.Paddle;
        Vector2 paddlePlace = new(float.Lerp(paddle.PreviousX, paddle.X, frame.Blend), playingField.PaddleY);
        Vector2 paddleSize = new(paddle.Width, playingField.PaddleThickness);
        painter.Draw(frame, look.Parts.Paddle, paddlePlace, paddleSize, look.Colors.Paddle, DrawLayer.Ball);

        Ball ball = match.Court.Ball;
        Vector2 ballPlace = Vector2.Lerp(ball.PreviousPosition, ball.Position, frame.Blend);
        Vector2 ballSize = new(2f * playingField.BallRadius);
        painter.Draw(frame, look.Parts.Ball, ballPlace, ballSize, look.Colors.Ball, DrawLayer.Ball);

        if (match.Phase == MatchPhase.ReadyToLaunch)
        {
            Vector2 arrowPlace = ballPlace + new Vector2(0f, look.Sizes.ArrowDistance);
            painter.Draw(frame, look.Parts.Arrow, arrowPlace, new Vector2(look.Sizes.Arrow), look.Colors.Ball, DrawLayer.Ball);
        }
    }

    /// <summary>One star is a won level, three are a won game and a cross is a lost game.</summary>
    private void DrawResult(Frame frame, MatchPhase phase)
    {
        if (phase is MatchPhase.ReadyToLaunch or MatchPhase.Playing)
        {
            return;
        }

        Vector2 middle = new(0f, (playingField.Top + playingField.Bottom) / 2f);
        Vector2 size = new(look.Sizes.Result);
        Vector2 wholeField = new(playingField.Width, playingField.Top - playingField.Bottom);
        DrawPlain(frame, middle, wholeField, look.Colors.Shade, DrawLayer.Shade);

        if (phase == MatchPhase.GameLost)
        {
            painter.Draw(frame, look.Parts.Cross, middle, size, look.Colors.Cross, DrawLayer.Result);
            return;
        }

        painter.Draw(frame, look.Parts.Star, middle, size, look.Colors.Star, DrawLayer.Result);

        if (phase == MatchPhase.GameWon)
        {
            Vector2 toNext = new(look.Sizes.ResultSpacing, 0f);
            painter.Draw(frame, look.Parts.Star, middle - toNext, size, look.Colors.Star, DrawLayer.Result);
            painter.Draw(frame, look.Parts.Star, middle + toNext, size, look.Colors.Star, DrawLayer.Result);
        }
    }

    private void DrawPlain(Frame frame, Vector2 center, Vector2 size, Color color, DrawLayer layer)
    {
        painter.Draw(frame, look.Parts.Plain, center, size, color, layer);
    }
}
