using Shvlchck.Core;

namespace Shvlchck.Games.Pong;

/// <summary>The two sides of the field. The player is on the left, the computer on the right.</summary>
internal enum Side
{
    Player,
    Computer,
}

/// <summary>The rules of one match, up to the winning score. It needs no window, and never draws.</summary>
internal sealed class Match
{
    private const float RadiansPerDegree = MathF.PI / 180f;

    private readonly RulesFile rules;
    private readonly RandomNumbers random;
    private readonly ComputerPlayer computer;
    private float serveSecondsLeft;
    private float speed;

    public Match(RulesFile rules, RandomNumbers random)
    {
        this.rules = rules;
        this.random = random;
        computer = new ComputerPlayer(rules, random);
        PrepareServe(random.NextBool(chance: 0.5f) ? Side.Player : Side.Computer);
    }

    public Ball Ball { get; } = new();

    public Paddle PlayerPaddle { get; } = new();

    public Paddle ComputerPaddle { get; } = new();

    public int PlayerScore { get; private set; }

    public int ComputerScore { get; private set; }

    /// <summary>Who has reached the winning score, or null while the match goes on.</summary>
    public Side? Winner { get; private set; }

    /// <summary>True while the ball waits in the middle.</summary>
    public bool IsServing => serveSecondsLeft > 0f;

    /// <summary>True when the ball bounced off a paddle in the last step.</summary>
    public bool HasHitPaddle { get; private set; }

    /// <summary>True when the ball bounced off the top or bottom in the last step.</summary>
    public bool HasHitWall { get; private set; }

    /// <summary>Who got a point in the last step, or null.</summary>
    public Side? PointWonBy { get; private set; }

    /// <summary>Plays one step. After the match nothing moves any more.</summary>
    /// <param name="playerDirection">Where the player moves the paddle, from -1 for down to 1 for up.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(float playerDirection, float seconds)
    {
        Hold();

        if (Winner is not null)
        {
            return;
        }

        PlayerPaddle.Move(playerDirection * rules.PlayerPaddleSpeed * seconds, FarthestPaddlePlace());
        computer.Move(ComputerPaddle, Ball, FarthestPaddlePlace(), seconds);

        if (IsServing)
        {
            serveSecondsLeft -= seconds;
            return;
        }

        MoveBall(seconds);
        CountPoint();
    }

    /// <summary>A step in which nothing moves, such as during a pause. Without it, the picture would tremble.</summary>
    public void Hold()
    {
        HasHitPaddle = false;
        HasHitWall = false;
        PointWonBy = null;
        Ball.RememberPlace();
        PlayerPaddle.RememberPlace();
        ComputerPaddle.RememberPlace();
    }

    private float FarthestPaddlePlace()
    {
        return Math.Max(0f, (rules.FieldHeight - rules.PaddleHeight) / 2f);
    }

    /// <summary>Puts the ball in the middle. After the wait it flies toward the receiver.</summary>
    private void PrepareServe(Side receiver)
    {
        speed = rules.BallStartSpeed;
        serveSecondsLeft = rules.SecondsBeforeServe;
        float angle = random.NextFloat(-rules.MaxServeAngleDegrees, rules.MaxServeAngleDegrees) * RadiansPerDegree;
        Aim(receiver, angle);
        Ball.PutAt(0f, 0f);
        computer.ChooseAim();
    }

    private void Aim(Side receiver, float angle)
    {
        float direction = receiver == Side.Player ? -1f : 1f;
        Ball.VelocityX = direction * speed * MathF.Cos(angle);
        Ball.VelocityY = speed * MathF.Sin(angle);
    }

    /// <summary>Looks at the whole way of the ball, so that a fast ball cannot pass through a paddle.</summary>
    private void MoveBall(float seconds)
    {
        Side receiver = Ball.VelocityX < 0f ? Side.Player : Side.Computer;
        float direction = receiver == Side.Player ? -1f : 1f;
        float face = direction * (rules.PaddleDistance - (rules.PaddleWidth / 2f) - (rules.BallSize / 2f));
        float secondsToFace = (face - Ball.X) / Ball.VelocityX;

        if (secondsToFace < 0f || secondsToFace > seconds)
        {
            Fly(seconds);
            return;
        }

        Fly(secondsToFace);
        Paddle paddle = receiver == Side.Player ? PlayerPaddle : ComputerPaddle;
        TryToBounce(paddle, receiver);
        Fly(seconds - secondsToFace);
    }

    private void Fly(float seconds)
    {
        float limit = (rules.FieldHeight - rules.BallSize) / 2f;
        float y = Ball.Y + (Ball.VelocityY * seconds);

        if (Math.Abs(y) > limit)
        {
            y = Math.Clamp((2f * MathF.CopySign(limit, y)) - y, -limit, limit);
            Ball.VelocityY = -Ball.VelocityY;
            HasHitWall = true;
        }

        Ball.MoveTo(Ball.X + (Ball.VelocityX * seconds), y);
    }

    private void TryToBounce(Paddle paddle, Side side)
    {
        float reach = (rules.PaddleHeight + rules.BallSize) / 2f;
        float offset = Ball.Y - paddle.Y;

        if (Math.Abs(offset) > reach)
        {
            return;
        }

        HasHitPaddle = true;
        speed = Math.Min(speed + rules.BallSpeedGain, rules.BallMaxSpeed);

        // The farther from the middle of the paddle, the steeper the ball leaves.
        float angle = offset / reach * rules.MaxBounceAngleDegrees * RadiansPerDegree;
        Aim(side == Side.Player ? Side.Computer : Side.Player, angle);

        if (side == Side.Player)
        {
            computer.ChooseAim();
        }
    }

    private void CountPoint()
    {
        if (Math.Abs(Ball.X) <= (rules.FieldWidth + rules.BallSize) / 2f)
        {
            return;
        }

        Side scorer = Ball.X > 0f ? Side.Player : Side.Computer;
        PointWonBy = scorer;

        if (scorer == Side.Player)
        {
            PlayerScore++;
        }
        else
        {
            ComputerScore++;
        }

        if (Math.Max(PlayerScore, ComputerScore) >= rules.WinningScore)
        {
            Winner = scorer;
            return;
        }

        PrepareServe(scorer == Side.Player ? Side.Computer : Side.Player);
    }
}
