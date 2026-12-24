namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>Two balls that touch, or can meet in this small move. What the one gives, the other one loses.</summary>
internal sealed class BallPair
{
    /// <summary>
    /// Two balls that are deep inside each other, because a game put one there, move apart by at most this part of the smaller
    /// radius in one move. If they jumped apart, one of them could land behind a wall or below the ground.
    /// </summary>
    private const double LongestWayOut = 1.0 / 8.0;

    private PreciseVector normal;
    private double gap;
    private double slowestDeparture;
    private double friction;

    /// <summary>How hard the two press against each other so far. It is a speed times a mass.</summary>
    private double strength;

    private PreciseVector push;

    public BallMove First { get; private set; } = null!;

    public BallMove Second { get; private set; } = null!;

    private double InverseMasses => First.Ball.InverseMass + Second.Ball.InverseMass;

    /// <summary>Looks at two balls, in the places where they are now.</summary>
    public void Begin(BallMove first, BallMove second)
    {
        First = first;
        Second = second;
        PreciseVector way = first.Ball.ExactPosition - second.Ball.ExactPosition;
        double distance = way.Length;

        // Two balls in the same place have no direction between them. That can only happen when one is put into the other.
        normal = distance > 0.0 ? way / distance : new PreciseVector(0.0, 1.0, 0.0);
        gap = distance - first.Ball.Radius - second.Ball.Radius;
    }

    /// <summary>Starts to work out the pushes. Both balls must have started before.</summary>
    public void Prepare(in MoveRules rules, bool isCalm)
    {
        double approach = -PreciseVector.Dot(First.Start.Velocity - Second.Start.Velocity, normal);
        double pullAway = PreciseVector.Dot(First.Pull - Second.Pull, normal);
        slowestDeparture = Grip.FindSlowestDeparture(gap, approach, pullAway, isCalm ? 0.0 : rules.BallBounciness, rules);
        friction = isCalm ? 0.0 : rules.BallFriction;
        strength = 0.0;
        push = PreciseVector.Zero;
    }

    public void Apply()
    {
        PushApart();
        PushAgainstSlip();
    }

    /// <summary>How far the two would come inside each other, beyond where they already are.</summary>
    public double FindOverlap(double seconds)
    {
        double approach = -PreciseVector.Dot(First.Solved.Velocity - Second.Solved.Velocity, normal);
        return (approach * seconds) - Math.Max(gap, 0.0);
    }

    /// <summary>Moves two balls apart that are inside each other. The lighter one gives way more.</summary>
    public void AddWayOut()
    {
        if (gap < 0.0)
        {
            double way = Math.Min(-gap, LongestWayOut * Math.Min(First.Ball.Radius, Second.Ball.Radius));
            First.WayOut += normal * (way * First.Ball.InverseMass / InverseMasses);
            Second.WayOut -= normal * (way * Second.Ball.InverseMass / InverseMasses);
        }
    }

    public void AddContacts()
    {
        if (strength > 0.0)
        {
            PreciseVector place = Second.Ball.ExactPosition + (normal * Second.Ball.Radius);
            AddContact(First.Ball, place, normal, Second.Ball);
            AddContact(Second.Ball, place, -normal, First.Ball);
        }
    }

    private void AddContact(Ball ball, PreciseVector place, PreciseVector direction, Ball otherBall)
    {
        ball.AddContact(new Contact(
            place.ToVector3(),
            direction.ToVector3(),
            (float)(strength * ball.InverseMass),
            Surface: null,
            MovingSurface: null,
            otherBall));
    }

    private void PushApart()
    {
        double departure = PreciseVector.Dot(First.Solved.Velocity - Second.Solved.Velocity, normal);
        double newStrength = Math.Max(strength + ((slowestDeparture - departure) / InverseMasses), 0.0);
        PreciseVector change = normal * (newStrength - strength);
        strength = newStrength;
        First.Solved = First.Solved.PushCenter(change * First.Ball.InverseMass);
        Second.Solved = Second.Solved.PushCenter(-change * Second.Ball.InverseMass);
    }

    /// <summary>Where they touch, the surfaces of two balls that spin the same way move against each other.</summary>
    private void PushAgainstSlip()
    {
        PreciseVector turning = (First.Solved.Spin * First.Ball.Radius) + (Second.Solved.Spin * Second.Ball.Radius);
        PreciseVector slip = (First.Solved.Velocity - Second.Solved.Velocity - PreciseVector.Cross(turning, normal)).RemoveAlong(normal);
        PreciseVector wantedPush = push - (slip * (Motion.SlipShare / InverseMasses));
        PreciseVector newPush = wantedPush.LimitLength(friction * strength);
        PreciseVector change = newPush - push;
        push = newPush;
        First.Solved = First.Solved.PushAlongSurface(change * First.Ball.InverseMass, normal, First.Ball.Radius);
        Second.Solved = Second.Solved.PushAlongSurface(-change * Second.Ball.InverseMass, -normal, Second.Ball.Radius);
    }
}
