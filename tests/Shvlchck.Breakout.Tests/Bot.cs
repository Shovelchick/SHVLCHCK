using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>A player that never misses. It shows that a level can be won.</summary>
internal static class Bot
{
    /// <summary>Different places on the paddle, so that the ball goes everywhere.</summary>
    private static readonly float[] Offsets = [0.2f, -1.1f, 1.7f, -0.5f, 0.9f, -1.8f, 1.3f];

    /// <summary>Chooses where the paddle should be.</summary>
    /// <param name="court">The court.</param>
    /// <param name="field">The sizes of the field.</param>
    /// <param name="step">The number of the step, which decides about the angle.</param>
    public static float ChooseTarget(Court court, Field field, int step)
    {
        Ball ball = court.Ball;
        float target = ball.Position.X;

        if (ball.Direction.Y < 0f)
        {
            float toPaddle = (court.Paddle.Box.Top + field.BallRadius - ball.Position.Y) / ball.Direction.Y;
            target = BounceBetweenWalls(ball.Position.X + (ball.Direction.X * toPaddle), field);
        }

        return target + Offsets[step / 150 % Offsets.Length];
    }

    private static float BounceBetweenWalls(float x, Field field)
    {
        float farthest = field.Right - field.BallRadius;

        while (MathF.Abs(x) > farthest)
        {
            x = (2f * MathF.CopySign(farthest, x)) - x;
        }

        return x;
    }
}
