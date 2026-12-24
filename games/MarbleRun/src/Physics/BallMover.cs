namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>Moves a ball by one small move at a time.</summary>
internal sealed class BallMover
{
    /// <summary>
    /// A move is never longer than this part of the radius. Far less than the whole radius is needed, so that the center can
    /// never jump over a surface, and so that a ball that rolls around an edge follows its shape.
    /// </summary>
    private const double LongestMove = 1.0 / 8.0;

    /// <summary>Even a slow ball gets this many moves in a step, which makes bounces and curves more exact.</summary>
    private const int FewestMoves = 4;

    /// <summary>Surfaces are looked for a little farther away than the ball can move, as a part of the radius.</summary>
    private const double ExtraReach = 0.01;

    private readonly NearPointFinder finder = new();
    private readonly ContactSolver solver = new();
    private readonly List<NearPoint> nearPoints = [];

    /// <summary>Finds how many small moves the ball needs in a step.</summary>
    public static int CountMoves(Ball ball, PreciseVector gravity, double seconds)
    {
        double highestSpeed = Math.Min(GetReachableSpeed(ball, ball.ExactVelocity, gravity, seconds), ball.HighestSpeed);
        double moves = Math.Ceiling(highestSpeed * seconds / (ball.Radius * LongestMove));
        return (int)Math.Max(moves, FewestMoves);
    }

    public void Move(Ball ball, IReadOnlyList<Surface> surfaces, PreciseVector gravity, double seconds, double slowestBounce)
    {
        Motion before = new(ball.ExactVelocity.LimitLength(ball.HighestSpeed), ball.ExactSpin);
        PreciseVector pulled = (before.Velocity + ((gravity + ball.ExactPush) * seconds)).LimitLength(ball.HighestSpeed);
        FindNearPoints(ball, surfaces, GetReachableSpeed(ball, before.Velocity, gravity, seconds) * seconds);

        Motion motion = solver.Solve(before, pulled - before.Velocity, ball.Radius, nearPoints, seconds, slowestBounce);
        ball.ExactVelocity = motion.Velocity.LimitLength(ball.HighestSpeed);
        ball.ExactSpin = motion.Spin;
        ball.ExactPosition += (ball.ExactVelocity * seconds) + FindWayOut();
        ball.ExactRotation = ball.ExactRotation.Turn(motion.Spin * seconds);
        AddContacts(ball);
    }

    /// <summary>The speed that the ball can have at most after this time. A ball that spins faster than it rolls speeds up.</summary>
    private static double GetReachableSpeed(Ball ball, PreciseVector velocity, PreciseVector gravity, double seconds)
    {
        return velocity.Length + ((gravity + ball.ExactPush).Length * seconds) + (ball.ExactSpin.Length * ball.Radius);
    }

    private void FindNearPoints(Ball ball, IReadOnlyList<Surface> surfaces, double distance)
    {
        nearPoints.Clear();

        for (int index = 0; index < surfaces.Count; index++)
        {
            finder.Find(surfaces[index], ball.ExactPosition, ball.Radius, distance + (ball.Radius * ExtraReach), nearPoints);
        }
    }

    /// <summary>
    /// The way out of every surface that the ball is inside of. In normal play this only corrects rounding, because no move ends
    /// inside a surface. It changes the place but not the speed, so it cannot shoot the ball away.
    /// </summary>
    private PreciseVector FindWayOut()
    {
        PreciseVector way = PreciseVector.Zero;

        foreach (NearPoint nearPoint in nearPoints)
        {
            double depth = -nearPoint.Gap - PreciseVector.Dot(way, nearPoint.Normal);

            if (nearPoint.Gap < 0.0 && depth > 0.0)
            {
                way += nearPoint.Normal * depth;
            }
        }

        return way;
    }

    private void AddContacts(Ball ball)
    {
        for (int index = 0; index < nearPoints.Count; index++)
        {
            double strength = solver.GetStrength(index);

            if (strength > 0.0)
            {
                NearPoint nearPoint = nearPoints[index];
                ball.AddContact(new Contact(nearPoint.Place.ToVector3(), nearPoint.Normal.ToVector3(), (float)strength));
            }
        }
    }
}
