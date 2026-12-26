using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>A way that takes a fixed number of steps and gets slower evenly, such as a roll or being knocked back.</summary>
/// <param name="Direction">Where it goes. It is one tile long, and Y points up.</param>
/// <param name="FirstSpeed">The speed at the very start, in tiles per second.</param>
/// <param name="EndSpeedShare">How much of it is left at the end.</param>
/// <param name="Steps">How many steps it takes.</param>
internal readonly record struct Push(Vector2 Direction, float FirstSpeed, float EndSpeedShare, int Steps)
{
    /// <summary>Makes a push that is exactly as long as it should be when nothing is in the way.</summary>
    public static Push Over(Vector2 direction, float tiles, int steps, float endSpeedShare, int stepsPerSecond)
    {
        float averageShare = (1f + endSpeedShare) / 2f;
        return new Push(direction, tiles * stepsPerSecond / (steps * averageShare), endSpeedShare, steps);
    }

    public static Push Of(KnockBackRules rules, Vector2 direction, StepTimes times)
    {
        return Over(direction, rules.Tiles, times.CountAtLeastOne(rules.Seconds), endSpeedShare: 0f, times.StepsPerSecond);
    }

    /// <summary>Gives the velocity for a step.</summary>
    /// <param name="step">Which step of the push it is. The first one is 1. After the last one the velocity is zero.</param>
    public Vector2 GetVelocity(int step)
    {
        if (step > Steps)
        {
            return Vector2.Zero;
        }

        float partOver = (step - 0.5f) / Steps;
        return Direction * (FirstSpeed * (1f - ((1f - EndSpeedShare) * partOver)));
    }
}
