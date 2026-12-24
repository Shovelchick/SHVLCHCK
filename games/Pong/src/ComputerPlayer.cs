using Shvlchck.Core;

namespace Shvlchck.Games.Pong;

/// <summary>
/// Moves the right paddle. It follows the ball with a limited speed, and aims a little beside it, so that it can be beaten.
/// </summary>
internal sealed class ComputerPlayer(RulesFile rules, RandomNumbers random)
{
    private float aimError;

    /// <summary>Decides how far beside the ball it aims from now on.</summary>
    public void ChooseAim()
    {
        aimError = random.NextFloat(-rules.ComputerAimError, rules.ComputerAimError);
    }

    public void Move(Paddle paddle, Ball ball, float farthest, float seconds)
    {
        // While the ball flies away, it goes back to the middle.
        float target = ball.VelocityX > 0f ? ball.Y + aimError : 0f;
        float longestMove = rules.ComputerPaddleSpeed * seconds;
        paddle.Move(Math.Clamp(target - paddle.Y, -longestMove, longestMove), farthest);
    }
}
