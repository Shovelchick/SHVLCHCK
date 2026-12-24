namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>Works out how the surfaces near a group of balls, and the balls themselves, change the motion of each one.</summary>
/// <remarks>
/// Every surface pushes a ball just enough that it cannot get inside, then grips it, and then brakes its rolling. Two balls push
/// each other in the same way. What one of them does can disturb another one, so this is repeated until nothing changes any
/// more. A later round can take back what an earlier one gave, but nothing ever pulls.
/// </remarks>
internal sealed class ContactSolver
{
    /// <summary>Two surfaces that form a narrow wedge need the most rounds. With a single surface, two are enough.</summary>
    private const int MostRounds = 30;

    /// <summary>A push has to get through a whole row of balls, one more ball with each round, and back again.</summary>
    private const int MostRoundsForSeveralBalls = 100;

    /// <summary>A round that changes no speed by more than this, in units per second, is the last one.</summary>
    private const double SmallestChange = 1e-10;

    /// <summary>A ball that would come farther inside something, as a part of its radius, has not found a way out.</summary>
    private const double DeepestOverlap = 0.0002;

    /// <summary>
    /// Balls with less energy than this stand still. They move far less than anyone could ever see. Without this, they could get
    /// slower forever, until their energy is too small a number to calculate with.
    /// </summary>
    private const double SmallestEnergy = 1e-24;

    /// <summary>How much energy or speed may appear by rounding, as a part of what there is.</summary>
    private const double Rounding = 1e-6;

    /// <summary>Works out a small move of a group.</summary>
    /// <returns>
    /// False when a surface that moves has to wait, because a ball cannot get out of its way. All groups have to be worked out
    /// again then, because the surface may touch balls of other groups too.
    /// </returns>
    public bool Solve(BallGroup group, in MoveRules rules)
    {
        FindMotions(group, rules, isCalm: false);

        if (IsPossible(group, rules.Seconds))
        {
            return true;
        }

        // Two bounces or kicks against each other in a narrow place may have no solution, and neither may a ball that is held by
        // friction on two sides. Without all that there is one, unless the ball is really stuck.
        FindMotions(group, rules, isCalm: true);
        return IsPossible(group, rules.Seconds) || !StopPushingSurfaces(group);
    }

    private static void FindMotions(BallGroup group, in MoveRules rules, bool isCalm)
    {
        for (int index = 0; index < group.Balls.Count; index++)
        {
            group.Balls[index].Prepare(rules, isCalm);
        }

        for (int index = 0; index < group.Pairs.Count; index++)
        {
            group.Pairs[index].Prepare(rules, isCalm);
        }

        int mostRounds = group.Pairs.Count == 0 ? MostRounds : MostRoundsForSeveralBalls;
        double change = double.PositiveInfinity;

        for (int round = 0; round < mostRounds && change >= SmallestChange; round++)
        {
            change = PlayRound(group);
        }

        if (!IsMovedBySurface(group))
        {
            LimitEnergy(group);
        }

        LimitSpeed(group);
    }

    /// <returns>How much the round has changed the speed of the ball that it changed the most.</returns>
    private static double PlayRound(BallGroup group)
    {
        for (int index = 0; index < group.Balls.Count; index++)
        {
            group.Balls[index].BeginRound();
            group.Balls[index].ApplyGrips();
        }

        for (int index = 0; index < group.Pairs.Count; index++)
        {
            group.Pairs[index].Apply();
        }

        double change = 0.0;

        for (int index = 0; index < group.Balls.Count; index++)
        {
            change = Math.Max(change, group.Balls[index].FindChangeInRound());
        }

        return change;
    }

    /// <summary>
    /// A ball that bounces off two surfaces at once could be shot out of the narrow space between them. Whatever happens, all
    /// balls together must not get more energy than they had, except for what gravity, the player and bumpers really give them.
    /// </summary>
    /// <remarks>
    /// Slowed down by a factor f, the balls have the energy f * f * energy and receive f * received. The largest f that keeps the
    /// first within the second and the energy before is the solution of a quadratic equation.
    /// </remarks>
    private static void LimitEnergy(BallGroup group)
    {
        (double energy, double received, double energyBefore) = FindEnergies(group);

        if (energy > energyBefore + received)
        {
            double factor = energy > SmallestEnergy
                ? (received + Math.Sqrt((received * received) + (4.0 * energy * energyBefore))) / (2.0 * energy)
                : 0.0;

            for (int index = 0; index < group.Balls.Count; index++)
            {
                group.Balls[index].Solved = group.Balls[index].Solved.Scale(factor);
            }
        }
    }

    /// <returns>
    /// The energy that the balls have now, what gravity and the player give them on their way, and what they had before together
    /// with what surfaces gave them.
    /// </returns>
    private static (double Energy, double Received, double EnergyBefore) FindEnergies(BallGroup group)
    {
        double energy = 0.0;
        double received = 0.0;
        double energyBefore = 0.0;

        for (int index = 0; index < group.Balls.Count; index++)
        {
            BallMove ball = group.Balls[index];
            energy += ball.SolvedEnergy / ball.Ball.InverseMass;
            received += PreciseVector.Dot(ball.Pull, ball.Solved.Velocity) / ball.Ball.InverseMass;
            energyBefore += (ball.StartEnergy + ball.FindGivenEnergy()) / ball.Ball.InverseMass;
        }

        return (energy, received, energyBefore);
    }

    /// <summary>
    /// When one ball is too fast, the whole group gets slower by the same factor. Slowing down only that one could let another
    /// ball run into it.
    /// </summary>
    private static void LimitSpeed(BallGroup group)
    {
        double factor = 1.0;

        for (int index = 0; index < group.Balls.Count; index++)
        {
            BallMove ball = group.Balls[index];
            double speedSquared = ball.Solved.Velocity.LengthSquared;

            if (speedSquared > ball.FastestAllowed * ball.FastestAllowed)
            {
                factor = Math.Min(factor, ball.FastestAllowed / Math.Sqrt(speedSquared));
            }
        }

        for (int index = 0; index < group.Balls.Count && factor < 1.0; index++)
        {
            Motion solved = group.Balls[index].Solved;
            group.Balls[index].Solved = solved with { Velocity = solved.Velocity * factor };
        }
    }

    private static bool IsMovedBySurface(BallGroup group)
    {
        for (int index = 0; index < group.Balls.Count; index++)
        {
            if (group.Balls[index].IsMovedBySurface())
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Tells whether every ball found a way, without getting inside anything or being shot away.</summary>
    private static bool IsPossible(BallGroup group, double seconds)
    {
        for (int index = 0; index < group.Balls.Count; index++)
        {
            BallMove ball = group.Balls[index];

            if (ball.FindOverlap(seconds) > DeepestOverlap * ball.Ball.Radius)
            {
                return false;
            }
        }

        for (int index = 0; index < group.Pairs.Count; index++)
        {
            BallPair pair = group.Pairs[index];
            double smallerRadius = Math.Min(pair.First.Ball.Radius, pair.Second.Ball.Radius);

            if (pair.FindOverlap(seconds) > DeepestOverlap * smallerRadius)
            {
                return false;
            }
        }

        return !IsMovedBySurface(group) || (HasPossibleEnergy(group) && HasPossibleSpeed(group));
    }

    private static bool HasPossibleEnergy(BallGroup group)
    {
        (double energy, double received, double energyBefore) = FindEnergies(group);
        return energy <= energyBefore + received + (energy * Rounding);
    }

    /// <summary>
    /// A surface that squeezes a ball out of a narrow place could make it much faster than itself, and shoot it away like a wet
    /// piece of soap. It has to wait instead when the ball would get more speed than a hit can give.
    /// </summary>
    private static bool HasPossibleSpeed(BallGroup group)
    {
        bool isPushed = false;
        double speedFromHits = 0.0;
        double ballSpeed = 0.0;
        double fastest = 0.0;

        for (int index = 0; index < group.Balls.Count; index++)
        {
            BallMove ball = group.Balls[index];
            isPushed |= ball.IsInTheWay();
            speedFromHits = Math.Max(speedFromHits, ball.FindMostSpeedFromHits());
            double startSpeed = ball.Start.Velocity.Length + (ball.Start.Spin.Length * ball.Ball.Radius) + ball.Pull.Length;
            ballSpeed = Math.Max(ballSpeed, startSpeed);
            fastest = Math.Max(fastest, ball.Solved.Velocity.Length);
        }

        return !isPushed || fastest <= (ballSpeed + speedFromHits) * (1.0 + Rounding);
    }

    /// <returns>Whether there was a surface to stop.</returns>
    private static bool StopPushingSurfaces(BallGroup group)
    {
        bool hasStoppedOne = false;

        for (int index = 0; index < group.Balls.Count; index++)
        {
            hasStoppedOne |= group.Balls[index].StopPushingSurfaces();
        }

        return hasStoppedOne;
    }
}
