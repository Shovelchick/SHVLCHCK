namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>Works out how the surfaces near a ball change its motion.</summary>
/// <remarks>
/// Every surface pushes the ball just enough that it cannot get inside, then grips it, and then brakes its rolling. What one
/// surface does can disturb another one, so this is repeated until nothing changes any more. A later round can take back what
/// an earlier one gave, but a surface never pulls.<br/>
/// Balls that push each other will need a place in this too. Then the pushes on all balls belong in one list, which is solved
/// for all of them together.
/// </remarks>
internal sealed class ContactSolver
{
    /// <summary>Two surfaces that form a narrow wedge need the most rounds. With a single surface, two are enough.</summary>
    private const int MostRounds = 30;

    /// <summary>A round that changes no speed by more than this, in units per second, is the last one.</summary>
    private const double SmallestChange = 1e-10;

    private Grip[] grips = new Grip[8];

    /// <param name="before">How the ball moves at the start.</param>
    /// <param name="pull">How much gravity and the push of the player change the velocity in this time.</param>
    /// <param name="radius">The radius of the ball.</param>
    /// <param name="nearPoints">The places that the ball touches or can reach.</param>
    /// <param name="seconds">How long the ball moves afterwards.</param>
    /// <param name="slowestBounce">The ball does not bounce off a surface that it approaches more slowly than this.</param>
    /// <returns>A motion that takes the ball into no surface.</returns>
    public Motion Solve(
        Motion before, PreciseVector pull, double radius, List<NearPoint> nearPoints, double seconds, double slowestBounce)
    {
        PrepareGrips(before.Velocity, pull, nearPoints, seconds, slowestBounce);
        Span<Grip> usedGrips = grips.AsSpan(0, nearPoints.Count);
        Motion solved = before.PushCenter(pull);

        for (int round = 0; round < MostRounds; round++)
        {
            Motion lastRound = solved;

            foreach (ref Grip grip in usedGrips)
            {
                solved = grip.Apply(solved, radius);
            }

            if ((solved.Velocity - lastRound.Velocity).Length + ((solved.Spin - lastRound.Spin).Length * radius) < SmallestChange)
            {
                break;
            }
        }

        return LimitEnergy(solved, before.GetEnergy(radius), pull, radius);
    }

    /// <summary>How strongly a surface pushed the ball away in the last solution.</summary>
    /// <param name="nearPointIndex">Which one of the near points.</param>
    public double GetStrength(int nearPointIndex)
    {
        return grips[nearPointIndex].Strength;
    }

    private void PrepareGrips(
        PreciseVector velocity, PreciseVector pull, List<NearPoint> nearPoints, double seconds, double slowestBounce)
    {
        if (grips.Length < nearPoints.Count)
        {
            grips = new Grip[nearPoints.Count * 2];
        }

        for (int index = 0; index < nearPoints.Count; index++)
        {
            NearPoint nearPoint = nearPoints[index];
            grips[index] = new Grip(nearPoint, FindSlowestDeparture(nearPoint, velocity, pull, seconds, slowestBounce));
        }
    }

    /// <summary>
    /// The slowest speed away from the surface that is allowed. It is negative for a surface that the ball has not reached yet:
    /// the ball may come closer until it just touches. The rest of its movement goes on, so no time is lost.<br/>
    /// A ball that bounces turns around first, and is pulled only on its way back. The other way around, every bounce would turn
    /// the pull around too, and give the ball energy that it never had.
    /// </summary>
    private static double FindSlowestDeparture(
        in NearPoint nearPoint, PreciseVector velocity, PreciseVector pull, double seconds, double slowestBounce)
    {
        double approach = -PreciseVector.Dot(velocity, nearPoint.Normal);
        double pullAway = PreciseVector.Dot(pull, nearPoint.Normal);
        double slowestWithoutBounce = -Math.Max(nearPoint.Gap, 0.0) / seconds;
        bool isHit = pullAway - approach < slowestWithoutBounce;
        return isHit && approach > slowestBounce
            ? Math.Max((approach * nearPoint.Material.Bounciness) + pullAway, slowestWithoutBounce)
            : slowestWithoutBounce;
    }

    /// <summary>
    /// A ball that bounces off two surfaces at once could be shot out of the narrow space between them. Whatever the surfaces do,
    /// it must not get more energy than it had, except for what gravity and the player really give it on its way.
    /// </summary>
    /// <remarks>
    /// Slowed down by a factor f, the ball has the energy f * f * energy and receives f * received. The largest f that keeps the
    /// first within the second and the energy before is the solution of a quadratic equation.
    /// </remarks>
    private static Motion LimitEnergy(Motion motion, double energyBefore, PreciseVector pull, double radius)
    {
        double energy = motion.GetEnergy(radius);
        double received = PreciseVector.Dot(pull, motion.Velocity);

        if (energy <= energyBefore + received)
        {
            return motion;
        }

        return motion.Scale((received + Math.Sqrt((received * received) + (4.0 * energy * energyBefore))) / (2.0 * energy));
    }

    /// <summary>What one surface does to the ball.</summary>
    /// <param name="nearPoint">Where the surface is.</param>
    /// <param name="slowestDeparture">The slowest speed away from the surface that is allowed.</param>
    private struct Grip(NearPoint nearPoint, double slowestDeparture)
    {
        private PreciseVector push;
        private PreciseVector brake;

        /// <summary>How much this has changed the speed away from the surface so far.</summary>
        public double Strength { get; private set; }

        public Motion Apply(Motion motion, double radius)
        {
            Motion pushedAway = PushAway(motion);
            Motion gripped = PushAgainstSlip(pushedAway, radius);
            return BrakeRolling(gripped, radius);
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
            PreciseVector wantedPush = push + motion.FindPushAgainstSlip(nearPoint.Normal, radius);
            PreciseVector newPush = wantedPush.LimitLength(nearPoint.Material.Friction * Strength);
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
}
