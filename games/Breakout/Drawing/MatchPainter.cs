using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws the whole game without the menus. It only looks at the match and never changes it.</summary>
internal sealed class MatchPainter(LookFile look, Field playingField, PartPainter painter, StatusPainter statusPainter)
{
    private readonly FieldCamera camera = new(playingField);

    /// <param name="frame">The picture to draw on.</param>
    /// <param name="match">The match.</param>
    /// <param name="isPlaying">False when a menu is in front, which covers the messages for the player.</param>
    public void Draw(Frame frame, Match match, bool isPlaying)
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

        if (match.Phase == MatchPhase.LevelWon)
        {
            DrawStar(frame);
        }

        if (isPlaying)
        {
            statusPainter.DrawMessage(frame, match);
        }
    }

    private void DrawFieldAndWalls(Frame frame)
    {
        float height = playingField.Top - playingField.Bottom;
        float sideX = playingField.Right + (playingField.WallThickness / 2f);
        DrawPlain(frame, new Vector2(0f, playingField.MiddleY), new Vector2(playingField.Width, height), look.Colors.Field, DrawLayer.Field);

        Vector2 sideSize = new(playingField.WallThickness, height);
        DrawPlain(frame, new Vector2(-sideX, playingField.MiddleY), sideSize, look.Colors.Walls, DrawLayer.Walls);
        DrawPlain(frame, new Vector2(sideX, playingField.MiddleY), sideSize, look.Colors.Walls, DrawLayer.Walls);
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

    /// <summary>A star shows that a level is won.</summary>
    private void DrawStar(Frame frame)
    {
        Vector2 middle = new(0f, playingField.MiddleY);
        Vector2 wholeField = new(playingField.Width, playingField.Top - playingField.Bottom);
        DrawPlain(frame, middle, wholeField, look.Colors.Shade, DrawLayer.Shade);
        painter.Draw(frame, look.Parts.Star, middle, new Vector2(look.Sizes.Star), look.Colors.Star, DrawLayer.Result);
    }

    private void DrawPlain(Frame frame, Vector2 center, Vector2 size, Color color, DrawLayer layer)
    {
        painter.Draw(frame, look.Parts.Plain, center, size, color, layer);
    }
}
