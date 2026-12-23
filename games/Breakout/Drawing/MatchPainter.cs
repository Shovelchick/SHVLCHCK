using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws the whole game. It only looks at the match and never changes it.</summary>
internal sealed class MatchPainter(LookFile look, Texture picture)
{
    private const float WallThickness = 0.5f;
    private const float ResultSize = 4f;

    /// <summary>A small gap around each brick, so that neighbors can be told apart.</summary>
    private const float BrickMargin = 0.05f;

    private readonly FieldCamera camera = new();
    private readonly PartPainter painter = new(picture);
    private readonly StatusPainter statusPainter = new(look, new PartPainter(picture));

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
        const float MiddleY = (Field.Top + Field.Bottom) / 2f;
        const float Height = Field.Top - Field.Bottom;
        const float SideX = Field.Right + (WallThickness / 2f);
        DrawPlain(frame, new Vector2(0f, MiddleY), new Vector2(Field.Width, Height), look.Colors.Field, DrawLayer.Field);

        Vector2 sideSize = new(WallThickness, Height);
        DrawPlain(frame, new Vector2(-SideX, MiddleY), sideSize, look.Colors.Walls, DrawLayer.Walls);
        DrawPlain(frame, new Vector2(SideX, MiddleY), sideSize, look.Colors.Walls, DrawLayer.Walls);
        DrawPlain(
            frame,
            new Vector2(0f, Field.Top + (WallThickness / 2f)),
            new Vector2(Field.Width + (2f * WallThickness), WallThickness),
            look.Colors.Walls,
            DrawLayer.Walls);
    }

    private void DrawBrick(Frame frame, Brick brick)
    {
        Box box = brick.Box.Grow(-BrickMargin);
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
        Vector2 paddlePlace = new(float.Lerp(paddle.PreviousX, paddle.X, frame.Blend), Field.PaddleY);
        Vector2 paddleSize = new(paddle.Width, Field.PaddleHeight);
        painter.Draw(frame, look.Parts.Paddle, paddlePlace, paddleSize, look.Colors.Paddle, DrawLayer.Ball);

        Ball ball = match.Court.Ball;
        Vector2 ballPlace = Vector2.Lerp(ball.PreviousPosition, ball.Position, frame.Blend);
        Vector2 ballSize = new(2f * Field.BallRadius);
        painter.Draw(frame, look.Parts.Ball, ballPlace, ballSize, look.Colors.Ball, DrawLayer.Ball);

        if (match.Phase == MatchPhase.ReadyToLaunch)
        {
            painter.Draw(frame, look.Parts.Arrow, ballPlace + Vector2.UnitY, Vector2.One, look.Colors.Ball, DrawLayer.Ball);
        }
    }

    /// <summary>One star is a won level, three are a won game and a cross is a lost game.</summary>
    private void DrawResult(Frame frame, MatchPhase phase)
    {
        if (phase is MatchPhase.ReadyToLaunch or MatchPhase.Playing)
        {
            return;
        }

        Vector2 middle = new(0f, (Field.Top + Field.Bottom) / 2f);
        Vector2 size = new(ResultSize);
        Vector2 wholeField = new(Field.Width, Field.Top - Field.Bottom);
        DrawPlain(frame, middle, wholeField, look.Colors.Shade, DrawLayer.Shade);

        if (phase == MatchPhase.GameLost)
        {
            painter.Draw(frame, look.Parts.Cross, middle, size, look.Colors.Cross, DrawLayer.Result);
            return;
        }

        painter.Draw(frame, look.Parts.Star, middle, size, look.Colors.Star, DrawLayer.Result);

        if (phase == MatchPhase.GameWon)
        {
            Vector2 toNext = new(ResultSize * 1.2f, 0f);
            painter.Draw(frame, look.Parts.Star, middle - toNext, size, look.Colors.Star, DrawLayer.Result);
            painter.Draw(frame, look.Parts.Star, middle + toNext, size, look.Colors.Star, DrawLayer.Result);
        }
    }

    private void DrawPlain(Frame frame, Vector2 center, Vector2 size, Color color, DrawLayer layer)
    {
        painter.Draw(frame, look.Parts.Plain, center, size, color, layer);
    }
}
