namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>How a solid ball moves and spins.</summary>
/// <remarks>
/// The mass of a ball plays no role while it touches only surfaces, because no ball can move them. So every force is given as
/// the change of speed that it causes. Only <see cref="BallPair"/> has to know how heavy the two balls are.
/// </remarks>
internal readonly record struct Motion(PreciseVector Velocity, PreciseVector Spin)
{
    /// <summary>How hard it is to spin a solid ball, for a mass and a radius of 1.</summary>
    private const double Inertia = 2.0 / 5.0;

    /// <summary>The same for a ball that turns around the place where it touches the ground, which is what rolling is.</summary>
    private const double RollingInertia = Inertia + 1.0;

    /// <summary>
    /// How much a push at the surface has to change the velocity to stop the ball from slipping there. The rest of the slip goes
    /// away because the push also spins the ball.
    /// </summary>
    public const double SlipShare = Inertia / RollingInertia;

    /// <summary>The energy of moving and spinning, for a mass of 1.</summary>
    public double GetEnergy(double radius)
    {
        return 0.5 * (Velocity.LengthSquared + (Inertia * radius * radius * Spin.LengthSquared));
    }

    /// <summary>Pushes the center of the ball, which does not spin it.</summary>
    public Motion PushCenter(PreciseVector change)
    {
        return this with { Velocity = Velocity + change };
    }

    /// <summary>Pushes the ball along the surface that it touches, which also spins it.</summary>
    /// <param name="change">How much the velocity changes.</param>
    /// <param name="normal">The direction from the surface to the center.</param>
    /// <param name="radius">The radius of the ball.</param>
    public Motion PushAlongSurface(PreciseVector change, PreciseVector normal, double radius)
    {
        PreciseVector spinChange = PreciseVector.Cross(change, normal) / (Inertia * radius);
        return new Motion(Velocity + change, Spin + spinChange);
    }

    /// <summary>Finds the push along the surface that would stop the ball from slipping.</summary>
    /// <param name="normal">The direction from the surface to the center.</param>
    /// <param name="radius">The radius of the ball.</param>
    /// <param name="surfaceVelocity">How the surface itself moves.</param>
    public PreciseVector FindPushAgainstSlip(PreciseVector normal, double radius, PreciseVector surfaceVelocity)
    {
        PreciseVector slip = (Velocity - surfaceVelocity - (PreciseVector.Cross(Spin, normal) * radius)).RemoveAlong(normal);
        return slip * -SlipShare;
    }

    /// <summary>Finds the turning force that would stop the ball from rolling, and from spinning on the spot like a top.</summary>
    public PreciseVector FindBrake(PreciseVector normal, double radius)
    {
        PreciseVector rolling = Spin.RemoveAlong(normal);
        PreciseVector onTheSpot = Spin - rolling;
        return ((rolling * RollingInertia) + (onTheSpot * Inertia)) * -(radius * radius);
    }

    /// <summary>Turns the ball around the place where it touches the surface. It does not start to slip by this.</summary>
    /// <param name="brake">A turning force like the one from <see cref="FindBrake"/>.</param>
    /// <param name="normal">The direction from the surface to the center.</param>
    /// <param name="radius">The radius of the ball.</param>
    /// <param name="push">How much the velocity changes. The surface has to grip the ball this much.</param>
    public Motion Brake(PreciseVector brake, PreciseVector normal, double radius, out PreciseVector push)
    {
        PreciseVector rolling = brake.RemoveAlong(normal);
        PreciseVector rollingChange = rolling / (RollingInertia * radius * radius);
        PreciseVector changeOnTheSpot = (brake - rolling) / (Inertia * radius * radius);
        push = PreciseVector.Cross(rollingChange, normal) * radius;
        return new Motion(Velocity + push, Spin + rollingChange + changeOnTheSpot);
    }

    /// <summary>Makes all movement slower by the same factor.</summary>
    public Motion Scale(double factor)
    {
        return new Motion(Velocity * factor, Spin * factor);
    }
}
