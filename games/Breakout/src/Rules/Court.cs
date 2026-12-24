using System.Numerics;
using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>The paddle, the ball and the bricks of one level, and how they touch each other.</summary>
internal sealed class Court
{
    /// <summary>A ball between many corners could bounce without moving on. It then waits for the next step.</summary>
    private const int MostBouncesPerStep = 32;

    private readonly LevelFile level;
    private readonly Field playingField;
    private readonly int paddleHitsBeforeLoopHelp;
    private readonly float loopHelpSlope;
    private readonly float widestSlope;
    private readonly float launchSlope;
    private readonly List<MatchEvent> events = [];
    private int paddleHitsWithoutBrick;

    public Court(Level level, RulesFile rules, Field playingField, Paddle paddle)
    {
        this.level = level.File;
        this.playingField = playingField;
        paddleHitsBeforeLoopHelp = rules.PaddleHitsBeforeLoopHelp;
        loopHelpSlope = ToSlope(rules.LoopHelpDegrees);
        widestSlope = ToSlope(rules.WidestBounceDegrees);
        launchSlope = ToSlope(rules.LaunchDegrees);
        Bricks = level.CreateBricks();
        BricksLeft = Bricks.Count;
        Paddle = paddle;
        PutBallOnPaddle();
    }

    public IReadOnlyList<Brick> Bricks { get; }

    public int BricksLeft { get; private set; }

    public Paddle Paddle { get; }

    public Ball Ball { get; } = new();

    /// <summary>What the ball touched during the last step.</summary>
    public IReadOnlyList<MatchEvent> Events => events;

    public bool IsBallLost => Ball.Position.Y < playingField.Bottom - playingField.BallRadius;

    /// <summary>Makes a new ball ready.</summary>
    public void PutBallOnPaddle()
    {
        Ball.Speed = level.BallSpeed;
        Ball.Place(GetPlaceOnPaddle());
        paddleHitsWithoutBrick = 0;
    }

    public void Launch()
    {
        Ball.SendUp(launchSlope);
    }

    /// <summary>Moves the paddle, with the ball resting on it.</summary>
    public void StepBeforeLaunch(PlayerMove move, float seconds)
    {
        Paddle.Step(move, seconds);
        Ball.BeginStep();
        Ball.Position = GetPlaceOnPaddle();
    }

    /// <summary>Moves the paddle and then the ball.</summary>
    /// <returns>The points for the bricks that broke.</returns>
    public int Step(PlayerMove move, float seconds)
    {
        events.Clear();
        Paddle.Step(move, seconds);
        Ball.BeginStep();
        float distanceLeft = Ball.Speed * seconds;
        int points = 0;

        for (int bounce = 0; bounce < MostBouncesPerStep; bounce++)
        {
            (Contact contact, Brick? brick, bool isPaddle) = FindFirstContact();

            if (contact.Distance >= distanceLeft)
            {
                Ball.Position += Ball.Direction * distanceLeft;
                break;
            }

            distanceLeft -= contact.Distance;
            MoveTo(contact);

            if (isPaddle)
            {
                BounceOffPaddle();
                continue;
            }

            Ball.Turn(contact.Bounce);
            points += brick is null ? HitWall() : Hit(brick);
        }

        return points;
    }

    private Vector2 GetPlaceOnPaddle()
    {
        return new Vector2(Paddle.X, Paddle.Box.Top + playingField.BallRadius);
    }

    private (Contact Contact, Brick? Brick, bool IsPaddle) FindFirstContact()
    {
        Contact first = FindWall();
        Brick? firstBrick = null;

        foreach (Brick brick in Bricks)
        {
            if (!brick.IsBroken
                && Sweep.Find(Ball.Position, Ball.Direction, brick.Box.Grow(playingField.BallRadius)) is Contact contact
                && IsBefore(contact, brick, first, firstBrick))
            {
                first = contact;
                firstBrick = brick;
            }
        }

        return FindPaddle() is Contact paddleContact && paddleContact.Distance < first.Distance
            ? (paddleContact, null, true)
            : (first, firstBrick, false);
    }

    /// <summary>When the ball touches two bricks at once, the one that it touches more counts.</summary>
    private bool IsBefore(Contact contact, Brick brick, Contact first, Brick? firstBrick)
    {
        if (contact.Distance != first.Distance || firstBrick is null)
        {
            return contact.Distance < first.Distance;
        }

        Vector2 place = Ball.Position + (Ball.Direction * contact.Distance);
        return Vector2.DistanceSquared(place, brick.Box.Center) < Vector2.DistanceSquared(place, firstBrick.Box.Center);
    }

    /// <summary>There is no wall at the bottom, so that contact can be infinitely far away.</summary>
    private Contact FindWall()
    {
        Vector2 direction = Ball.Direction;
        float wallX = direction.X > 0f ? playingField.Right - playingField.BallRadius : playingField.Left + playingField.BallRadius;
        float toSide = direction.X == 0f ? float.PositiveInfinity : MathF.Max(0f, (wallX - Ball.Position.X) / direction.X);
        float wallY = playingField.Top - playingField.BallRadius;
        float toTop = direction.Y <= 0f ? float.PositiveInfinity : MathF.Max(0f, (wallY - Ball.Position.Y) / direction.Y);

        return toSide < toTop ? new Contact(toSide, Bounce.Sideways, wallX) : new Contact(toTop, Bounce.Upright, wallY);
    }

    /// <summary>
    /// A ball that moves up passes the paddle. One that moves down is saved when it touches the paddle anywhere above its
    /// middle, also when the paddle moves into it from the side.
    /// </summary>
    private Contact? FindPaddle()
    {
        if (Ball.Direction.Y >= 0f)
        {
            return null;
        }

        Box box = Paddle.Box.Grow(playingField.BallRadius);

        if (box.Contains(Ball.Position))
        {
            return Ball.Position.Y >= playingField.PaddleY ? new Contact(0f, Bounce.Upright, box.Top) : null;
        }

        Contact? contact = Sweep.Find(Ball.Position, Ball.Direction, box);
        bool isAboveMiddle = contact is Contact found
            && Ball.Position.Y + (Ball.Direction.Y * found.Distance) >= playingField.PaddleY;
        return isAboveMiddle ? contact : null;
    }

    private void MoveTo(Contact contact)
    {
        Vector2 position = Ball.Position + (Ball.Direction * contact.Distance);

        // The exact place of the surface, so that rounding errors do not put the ball behind it.
        Ball.Position = contact.Bounce == Bounce.Sideways
            ? position with { X = contact.Place }
            : position with { Y = contact.Place };
    }

    private void BounceOffPaddle()
    {
        // The ball may have touched the end of the paddle.
        Ball.Position = Ball.Position with { Y = GetPlaceOnPaddle().Y };
        float reach = (Paddle.Width / 2f) + playingField.BallRadius;
        float slope = Math.Clamp((Ball.Position.X - Paddle.X) / reach, -1f, 1f) * widestSlope;
        Ball.SendUp(Math.Clamp(slope + GetExtraSlope(slope), -widestSlope, widestSlope));
        Ball.Speed = MathF.Min(Ball.Speed + level.BallSpeedGain, level.FastestBallSpeed);
        paddleHitsWithoutBrick++;
        AddEvent(MatchEventKind.PaddleHit);
    }

    /// <summary>Breaks up a loop between a paddle that does not move and the walls.</summary>
    private float GetExtraSlope(float slope)
    {
        float extraSlope = Math.Max(0, paddleHitsWithoutBrick - paddleHitsBeforeLoopHelp) * loopHelpSlope;
        return slope < 0f ? -extraSlope : extraSlope;
    }

    /// <summary>A wall gives no points.</summary>
    private int HitWall()
    {
        AddEvent(MatchEventKind.WallHit);
        return 0;
    }

    private void AddEvent(MatchEventKind kind)
    {
        events.Add(new MatchEvent(kind, Ball.Position.X));
    }

    private int Hit(Brick brick)
    {
        paddleHitsWithoutBrick = 0;
        brick.Hit();
        AddEvent(brick.IsBroken ? MatchEventKind.BrickBroken : MatchEventKind.BrickHit);

        if (!brick.IsBroken)
        {
            return 0;
        }

        BricksLeft--;
        return brick.Type.Points;
    }

    private static float ToSlope(float degrees)
    {
        return (float)Math.Tan(degrees * Math.PI / 180);
    }
}
