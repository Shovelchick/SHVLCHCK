namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>What one ball does in one small move. It is used again for every move, so that nothing has to be made anew.</summary>
internal sealed class BallMove(Ball ball)
{
    /// <summary>Surfaces are looked for a little farther away than the ball can move, as a part of the radius.</summary>
    private const double ExtraReach = 0.01;

    private readonly List<NearPoint> nearPoints = [];
    private Grip[] grips = new Grip[8];
    private Motion lastRound;

    public Ball Ball { get; } = ball;

    /// <summary>The number of the group of balls that this one belongs to. See <see cref="BallGroups"/>.</summary>
    public int Group { get; set; }

    /// <summary>How far away something can be and still meet the ball in this move.</summary>
    public double Reach { get; private set; }

    /// <summary>How the ball moves at the start. What the surface under it does is already in it.</summary>
    public Motion Start { get; private set; }

    /// <summary>How much gravity and the push of the player change the velocity.</summary>
    public PreciseVector Pull { get; private set; }

    /// <summary>The motion that has been worked out so far.</summary>
    public Motion Solved { get; set; }

    /// <summary>A small correction of the place for a ball that is inside something.</summary>
    public PreciseVector WayOut { get; set; }

    public double SolvedEnergy => Solved.GetEnergy(Ball.Radius);

    public double StartEnergy => Start.GetEnergy(Ball.Radius);

    /// <summary>The speed that the ball must not exceed in this move.</summary>
    public double FastestAllowed { get; private set; }

    private Span<Grip> Grips => grips.AsSpan(0, nearPoints.Count);

    /// <summary>The speed that a ball can have at most after some time. One that spins faster than it rolls speeds up.</summary>
    public static double GetReachableSpeed(Ball ball, PreciseVector gravity, double seconds)
    {
        double speed = Math.Min(ball.ExactVelocity.Length, ball.HighestSpeed);
        return speed + ((gravity + ball.ExactPush).Length * seconds) + (ball.ExactSpin.Length * ball.Radius);
    }

    /// <summary>Finds everything that the ball can meet in this move.</summary>
    /// <param name="surfaces">All fixed surfaces.</param>
    /// <param name="movingSurfaces">All surfaces that move.</param>
    /// <param name="finder">Finds the places on them.</param>
    /// <param name="rules">What is the same for all balls.</param>
    /// <param name="speedFromOthers">How much faster the ball can get when something hits it. 0 when there is nothing.</param>
    public void Begin(
        List<Surface> surfaces, List<MovingSurface> movingSurfaces, NearPointFinder finder, in MoveRules rules, double speedFromOthers)
    {
        double reachableSpeed = GetReachableSpeed(Ball, rules.Gravity, rules.Seconds) + speedFromOthers;
        double distance = (reachableSpeed * rules.Seconds) + (Ball.Radius * ExtraReach);
        Reach = distance;
        FastestAllowed = speedFromOthers > 0.0 ? Math.Min(Ball.HighestSpeed, reachableSpeed) : Ball.HighestSpeed;
        nearPoints.Clear();

        for (int index = 0; index < surfaces.Count; index++)
        {
            finder.Find(surfaces[index], Ball.ExactPosition, Ball.Radius, distance, nearPoints);
        }

        for (int index = 0; index < movingSurfaces.Count; index++)
        {
            finder.Find(movingSurfaces[index], Ball.ExactPosition, Ball.Radius, distance, nearPoints);
        }

        if (surfaces.Count + movingSurfaces.Count > 1)
        {
            RemoveCoveredPoints(rules.Seconds);
        }

        if (grips.Length < nearPoints.Count)
        {
            grips = new Grip[nearPoints.Count * 2];
        }
    }

    /// <summary>Starts to work out the motion.</summary>
    /// <param name="rules">What is the same for all balls.</param>
    /// <param name="isCalm">Whether everything only stops the ball. See <see cref="Grip"/>.</param>
    public void Prepare(in MoveRules rules, bool isCalm)
    {
        PreciseVector velocity = Ball.ExactVelocity.LimitLength(Ball.HighestSpeed) + FindCarry(rules.MovesPerStep);
        PreciseVector pulled = (velocity + ((rules.Gravity + Ball.ExactPush) * rules.Seconds)).LimitLength(Ball.HighestSpeed);
        Start = new Motion(velocity, Ball.ExactSpin);
        Pull = pulled - velocity;
        Solved = Start.PushCenter(Pull);

        for (int index = 0; index < nearPoints.Count; index++)
        {
            grips[index] = new Grip(nearPoints[index], velocity, Pull, rules, isCalm);
        }
    }

    public void BeginRound()
    {
        lastRound = Solved;
    }

    public void ApplyGrips()
    {
        foreach (ref Grip grip in Grips)
        {
            Solved = grip.Apply(Solved, Ball.Radius);
        }
    }

    /// <summary>How much the last round has changed the motion, as a speed.</summary>
    public double FindChangeInRound()
    {
        return (Solved.Velocity - lastRound.Velocity).Length + ((Solved.Spin - lastRound.Spin).Length * Ball.Radius);
    }

    /// <summary>The most energy, for a mass of 1, that surfaces can have given the ball.</summary>
    public double FindGivenEnergy()
    {
        double energy = 0.0;

        foreach (ref readonly Grip grip in Grips)
        {
            energy += grip.GivenEnergy;
        }

        return energy;
    }

    /// <summary>How far the ball would come inside a surface, beyond where it already is. Not above 0 when all is well.</summary>
    public double FindOverlap(double seconds)
    {
        double deepest = 0.0;

        foreach (ref readonly Grip grip in Grips)
        {
            deepest = Math.Max(deepest, grip.FindOverlap(Solved, seconds));
        }

        return deepest;
    }

    /// <summary>Whether a surface that moves at this moment presses against the ball.</summary>
    public bool IsMovedBySurface()
    {
        foreach (ref readonly Grip grip in Grips)
        {
            if (grip.IsMovedBySurface)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// How much faster the surfaces can make the ball that it has to get out of the way of. See <see cref="Grip.MostSpeedFromHit"/>.
    /// </summary>
    public double FindMostSpeedFromHits()
    {
        double most = 0.0;

        foreach (ref readonly Grip grip in Grips)
        {
            most = grip.IsInTheWay ? Math.Max(most, grip.MostSpeedFromHit) : most;
        }

        return most;
    }

    /// <summary>Whether the ball has to get out of the way of a surface.</summary>
    public bool IsInTheWay()
    {
        foreach (ref readonly Grip grip in Grips)
        {
            if (grip.IsInTheWay)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Lets every surface wait that the ball has to get out of the way of.</summary>
    /// <returns>Whether there was one.</returns>
    public bool StopPushingSurfaces()
    {
        bool hasStoppedOne = false;

        for (int index = 0; index < nearPoints.Count; index++)
        {
            if (grips[index].IsInTheWay)
            {
                nearPoints[index].MovingSurface?.Wait();
                hasStoppedOne = true;
            }
        }

        return hasStoppedOne;
    }

    /// <summary>
    /// Finds the way out of every surface that the ball is inside of. In normal play this only corrects rounding, because no
    /// move ends inside a surface. It changes the place but not the speed, so it cannot shoot the ball away.
    /// </summary>
    public void FindWayOut()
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

        WayOut = way;
    }

    /// <summary>Moves the ball in the way that was worked out.</summary>
    public void Finish(double seconds)
    {
        Ball.ExactVelocity = Solved.Velocity;
        Ball.ExactSpin = Solved.Spin;
        Ball.ExactPosition += (Solved.Velocity * seconds) + WayOut;
        Ball.ExactRotation = Ball.ExactRotation.Turn(Solved.Spin * seconds);
        AddContacts();
    }

    /// <summary>
    /// A surface that changes its speed takes a ball that lies on it along, as far as the ball can grip it. So a ball at rest
    /// keeps its place, and one that rolls goes on as if the surface stood still.
    /// </summary>
    /// <remarks>
    /// This is on purpose not what a real marble does. It would roll backward on a platform that starts to move, and keep only
    /// 2/7 of the movement. On a platform in a game that is annoying, because the player has done nothing.<br/>
    /// A ball that touches several surfaces is taken along by each one in the share in which it presses against it. Movement
    /// toward the ball is left out here, because the surface simply pushes the ball then.
    /// </remarks>
    private PreciseVector FindCarry(int movesPerStep)
    {
        PreciseVector change = PreciseVector.Zero;
        double strength = 0.0;
        double grip = 0.0;

        for (int index = 0; index < Ball.Touches.Count; index++)
        {
            Touch touch = Ball.Touches[index];
            strength += touch.Strength;

            if (touch.MovingSurface is MovingSurface surface)
            {
                change += surface.VelocityChange.RemoveAlong(touch.Normal) * touch.Strength;
                grip += touch.Friction * touch.Strength;
            }
        }

        // Surfaces change their speed only at the start of a step, but the ball grips them during all of its moves.
        return change == PreciseVector.Zero ? change : (change / strength).LimitLength(grip * movesPerStep);
    }

    private void RemoveCoveredPoints(double seconds)
    {
        double tolerance = SurfaceBuilder.SeamTolerance * Ball.Radius;
        int keptCount = 0;

        for (int index = 0; index < nearPoints.Count; index++)
        {
            if (!IsCovered(nearPoints[index], tolerance, seconds))
            {
                // Only edges are covered, and only by triangles, so no point is needed again after it was removed.
                (nearPoints[keptCount], nearPoints[index]) = (nearPoints[index], nearPoints[keptCount]);
                keptCount++;
            }
        }

        nearPoints.RemoveRange(keptCount, nearPoints.Count - keptCount);
    }

    private bool IsCovered(in NearPoint point, double tolerance, double seconds)
    {
        foreach (NearPoint other in nearPoints)
        {
            if (point.IsCoveredBy(other, tolerance, seconds))
            {
                return true;
            }
        }

        return false;
    }

    private void AddContacts()
    {
        Ball.Touches.Clear();

        for (int index = 0; index < nearPoints.Count; index++)
        {
            double strength = grips[index].Strength;

            if (strength > 0.0)
            {
                NearPoint nearPoint = nearPoints[index];
                Ball.Touches.Add(new Touch(nearPoint.Normal, strength, nearPoint.Material.Friction, nearPoint.MovingSurface));
                Ball.AddContact(new Contact(
                    nearPoint.Place.ToVector3(),
                    nearPoint.Normal.ToVector3(),
                    (float)strength,
                    nearPoint.Surface,
                    nearPoint.MovingSurface,
                    OtherBall: null));
            }
        }
    }
}
