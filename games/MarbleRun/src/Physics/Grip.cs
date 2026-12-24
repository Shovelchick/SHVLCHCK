namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>What one surface does to a ball in one small move: it pushes the ball away, grips it and brakes its rolling.</summary>
internal struct Grip
{
    /// <summary>
    /// A ball has to come at least this fast, in units per second, to be kicked by a bumper. It is far slower than anything that
    /// can be seen, and only keeps rounding from kicking a ball that lies still beside the bumper.
    /// </summary>
    private const double SlowestKickedHit = 0.001;

    /// <summary>Something much heavier that bounces off a ball makes it at most this many times as fast as it came.</summary>
    private const double FastestAfterHit = 2.0;

    private readonly NearPoint nearPoint;
    private readonly PreciseVector surfaceVelocity;
    private readonly double approach;
    private readonly double kick;
    private readonly double friction;

    /// <summary>The slowest speed in the direction away from the surface that is allowed.</summary>
    private readonly double slowestDeparture;

    private PreciseVector push;
    private PreciseVector brake;

    /// <param name="nearPoint">Where the surface is.</param>
    /// <param name="velocity">The velocity of the ball at the start of the move.</param>
    /// <param name="pull">How much gravity and the push of the player change this velocity.</param>
    /// <param name="rules">What is the same for all balls.</param>
    /// <param name="isCalm">
    /// Whether the surface only stops the ball, without bouncing or kicking it. A surface that moves toward the ball does not
    /// grip it then either. Otherwise a rough platform that pushes a ball over rough ground would jam it between the two.
    /// </param>
    public Grip(in NearPoint nearPoint, PreciseVector velocity, PreciseVector pull, in MoveRules rules, bool isCalm)
    {
        this.nearPoint = nearPoint;
        surfaceVelocity = nearPoint.SurfaceVelocity;
        approach = -PreciseVector.Dot(velocity - surfaceVelocity, nearPoint.Normal);
        double pullAway = PreciseVector.Dot(pull, nearPoint.Normal);
        double advance = PreciseVector.Dot(surfaceVelocity, nearPoint.Normal);
        friction = isCalm && advance > 0.0 ? 0.0 : nearPoint.Material.Friction;
        double departure = FindSlowestDeparture(
            nearPoint.Gap, approach, pullAway, isCalm ? 0.0 : nearPoint.Material.Bounciness, rules);

        if (!isCalm && nearPoint.Surface.Kick > 0f && IsHit(nearPoint.Gap, approach, pullAway, rules.Seconds)
            && approach - pullAway > SlowestKickedHit)
        {
            kick = nearPoint.Surface.Kick;
            departure = Math.Max(departure, kick);
        }

        slowestDeparture = departure + advance;
    }

    /// <summary>How much this has changed the speed away from the surface so far.</summary>
    public double Strength { get; private set; }

    /// <summary>Whether a surface that moves at this moment presses against the ball.</summary>
    public readonly bool IsMovedBySurface => Strength > 0.0 && surfaceVelocity != PreciseVector.Zero;

    /// <summary>Whether the surface moves toward the ball and presses against it. Then the ball has to get out of its way.</summary>
    public readonly bool IsInTheWay => Strength > 0.0 && PreciseVector.Dot(surfaceVelocity, nearPoint.Normal) > 0.0;

    /// <summary>
    /// How much faster a hit can make the ball. A surface that comes toward a ball at rest gives it at most twice its own speed.
    /// One that only goes on pushing the ball gives it almost nothing more.
    /// </summary>
    public readonly double MostSpeedFromHit => (FastestAfterHit * Math.Max(approach, 0.0)) + kick;

    /// <summary>
    /// The most energy, for a mass of 1, that the ball can have got from the movement of the surface and from its kick. A fixed
    /// surface without a kick gives none, and neither does one that does not press against the ball.
    /// </summary>
    public readonly double GivenEnergy => Strength > 0.0
        ? (Strength * kick) + PreciseVector.Dot((nearPoint.Normal * Strength) + push, surfaceVelocity)
        : 0.0;

    /// <summary>
    /// The slowest speed away from a surface or another ball that is allowed. It is negative while the two do not touch yet:
    /// they may come closer until they just touch. The rest of the movement goes on, so no time is lost.<br/>
    /// A ball that bounces turns around first, and is pulled only on its way back. The other way around, every bounce would turn
    /// the pull around too, and give the ball energy that it never had.
    /// </summary>
    /// <param name="gap">How far the two are from each other.</param>
    /// <param name="approach">How fast they come closer at the start of the move.</param>
    /// <param name="pullAway">How much gravity and the push of the player change that, in the direction away from each other.</param>
    /// <param name="bounciness">How much of the speed is left after a bounce.</param>
    /// <param name="rules">What is the same for all balls.</param>
    public static double FindSlowestDeparture(double gap, double approach, double pullAway, double bounciness, in MoveRules rules)
    {
        double slowestWithoutBounce = -Math.Max(gap, 0.0) / rules.Seconds;
        return approach > rules.SlowestBounce && IsHit(gap, approach, pullAway, rules.Seconds)
            ? Math.Max((approach * bounciness) + pullAway, slowestWithoutBounce)
            : slowestWithoutBounce;
    }

    public Motion Apply(Motion motion, double radius)
    {
        Motion pushedAway = PushAway(motion);
        Motion gripped = PushAgainstSlip(pushedAway, radius);
        return BrakeRolling(gripped, radius);
    }

    /// <summary>How far the ball would come inside the surface with this motion, beyond where it already is.</summary>
    public readonly double FindOverlap(Motion motion, double seconds)
    {
        double approach = -PreciseVector.Dot(motion.Velocity - surfaceVelocity, nearPoint.Normal);
        return (approach * seconds) - Math.Max(nearPoint.Gap, 0.0);
    }

    private static bool IsHit(double gap, double approach, double pullAway, double seconds)
    {
        return pullAway - approach < -Math.Max(gap, 0.0) / seconds;
    }

    private Motion PushAway(Motion motion)
    {
        double missingSpeed = slowestDeparture - PreciseVector.Dot(motion.Velocity, nearPoint.Normal);
        double newStrength = Math.Max(Strength + missingSpeed, 0.0);
        double change = newStrength - Strength;
        Strength = newStrength;
        return motion.PushCenter(nearPoint.Normal * change);
    }

    /// <summary>The surface can grip the ball only as strongly as it presses against it.</summary>
    private Motion PushAgainstSlip(Motion motion, double radius)
    {
        PreciseVector wantedPush = push + motion.FindPushAgainstSlip(nearPoint.Normal, radius, surfaceVelocity);
        PreciseVector newPush = wantedPush.LimitLength(friction * Strength);
        PreciseVector change = newPush - push;
        push = newPush;
        return motion.PushAlongSurface(change, nearPoint.Normal, radius);
    }

    private Motion BrakeRolling(Motion motion, double radius)
    {
        PreciseVector wantedBrake = brake + motion.FindBrake(nearPoint.Normal, radius);
        PreciseVector newBrake = wantedBrake.LimitLength(nearPoint.Material.RollingResistance * radius * Strength);
        PreciseVector change = newBrake - brake;
        brake = newBrake;
        Motion braked = motion.Brake(change, nearPoint.Normal, radius, out PreciseVector pushOfBrake);
        push += pushOfBrake;
        return braked;
    }
}
