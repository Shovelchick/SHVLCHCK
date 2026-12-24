namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>Moves everything in a world by one small move at a time.</summary>
internal sealed class BallMover
{
    /// <summary>
    /// A move is never longer than this part of the radius. Far less than the whole radius is needed, so that the center can
    /// never jump over a surface, and so that a ball that rolls around an edge follows its shape.
    /// </summary>
    private const double LongestMove = 1.0 / 8.0;

    /// <summary>Even a slow ball gets this many moves in a step, which makes bounces and curves more exact.</summary>
    private const int FewestMoves = 4;

    /// <summary>
    /// What is hit by something much heavier, or by something it bounces off, can get up to twice as fast as that. Usually it
    /// gets less, and this decides only how far to look for things in the way.
    /// </summary>
    private const double FastestAfterHit = 2.0;

    private readonly List<Surface> surfaces = [];
    private readonly List<MovingSurface> movingSurfaces = [];
    private readonly List<BallMove> balls = [];
    private readonly BallGroups groups = new();
    private readonly NearPointFinder finder = new();
    private readonly ContactSolver solver = new();
    private double fastestKick;

    public void Add(Surface surface)
    {
        surfaces.Add(surface);
        fastestKick = Math.Max(fastestKick, surface.Kick);
    }

    public void Add(MovingSurface surface)
    {
        movingSurfaces.Add(surface);
        fastestKick = Math.Max(fastestKick, surface.Shape.Kick);
    }

    public void Add(Ball ball)
    {
        balls.Add(new BallMove(ball));
    }

    /// <summary>Finds how many small moves are needed for a step, so that nothing gets too far in one of them.</summary>
    public int CountMoves(PreciseVector gravity, double seconds)
    {
        double smallestRadius = double.PositiveInfinity;
        double fastestBall = fastestKick;

        foreach (BallMove move in balls)
        {
            Ball ball = move.Ball;
            smallestRadius = Math.Min(smallestRadius, ball.Radius);
            fastestBall = Math.Max(
                fastestBall, Math.Min(BallMove.GetReachableSpeed(ball, gravity, seconds), ball.HighestSpeed));
        }

        double moves = Math.Ceiling((fastestBall + FindFastestSurface()) * seconds / (smallestRadius * LongestMove));
        return (int)Math.Max(moves, FewestMoves);
    }

    public void Move(in MoveRules rules)
    {
        foreach (MovingSurface surface in movingSurfaces)
        {
            surface.BeginMove();
        }

        double speedFromOthers = FindSpeedFromOthers(rules);

        foreach (BallMove ball in balls)
        {
            ball.Begin(surfaces, movingSurfaces, finder, rules, speedFromOthers);
        }

        groups.Form(balls);

        while (!SolveAllGroups(rules))
        {
            // Each time at least one more surface waits, so this ends when all of them do.
        }

        FinishMove(rules.Seconds);
    }

    private double FindFastestSurface()
    {
        double fastest = 0.0;

        foreach (MovingSurface surface in movingSurfaces)
        {
            fastest = Math.Max(fastest, surface.PlannedSpeed);
        }

        return fastest;
    }

    /// <summary>Finds how much faster any ball can get in this move because something hits it.</summary>
    private double FindSpeedFromOthers(in MoveRules rules)
    {
        double fastestBall = 0.0;

        for (int index = 0; index < balls.Count && balls.Count > 1; index++)
        {
            fastestBall = Math.Max(fastestBall, BallMove.GetReachableSpeed(balls[index].Ball, rules.Gravity, rules.Seconds));
        }

        return FastestAfterHit * (fastestBall + FindFastestSurface() + fastestKick);
    }

    /// <returns>False when a surface has to wait, so that everything must be worked out again.</returns>
    private bool SolveAllGroups(in MoveRules rules)
    {
        for (int index = 0; index < groups.Count; index++)
        {
            if (!solver.Solve(groups[index], rules))
            {
                return false;
            }
        }

        return true;
    }

    private void FinishMove(double seconds)
    {
        foreach (BallMove ball in balls)
        {
            ball.FindWayOut();
        }

        for (int index = 0; index < groups.Count; index++)
        {
            foreach (BallPair pair in groups[index].Pairs)
            {
                pair.AddContacts();
                pair.AddWayOut();
            }
        }

        foreach (BallMove ball in balls)
        {
            ball.Finish(seconds);
        }

        foreach (MovingSurface surface in movingSurfaces)
        {
            surface.FinishMove(seconds);
        }
    }
}
