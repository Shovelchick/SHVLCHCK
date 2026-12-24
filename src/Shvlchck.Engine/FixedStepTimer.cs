namespace Shvlchck.Engine;

/// <summary>Turns real time into a whole number of equal simulation steps.</summary>
internal sealed class FixedStepTimer
{
    /// <summary>After a stall, at most this many steps run before the next picture. The rest are dropped.</summary>
    public const int MostStepsPerFrame = 5;

    private readonly TimeProvider clock;
    private readonly int stepsPerSecond;
    private readonly long wholeStep;
    private long lastTimestamp;

    /// <summary>
    /// Time that has not become a step yet, in clock ticks multiplied by the steps per second. One step is then exactly
    /// the clock's frequency, so no rounding error builds up at any step rate.
    /// </summary>
    private long waitingTime;

    public FixedStepTimer(TimeProvider clock, int stepsPerSecond)
    {
        this.clock = clock;
        this.stepsPerSecond = stepsPerSecond;
        wholeStep = clock.TimestampFrequency;
        lastTimestamp = clock.GetTimestamp();
    }

    /// <summary>How far real time is into the next step, from 0 up to but not including 1.</summary>
    public float Blend => MathF.Min((float)((double)waitingTime / wholeStep), MathF.BitDecrement(1f));

    /// <summary>Says how many steps to run for the time since the last call.</summary>
    public int TakeDueSteps()
    {
        long timestamp = clock.GetTimestamp();
        waitingTime += (timestamp - lastTimestamp) * stepsPerSecond;
        lastTimestamp = timestamp;

        long dueSteps = waitingTime / wholeStep;
        waitingTime %= wholeStep;
        return (int)Math.Min(dueSteps, MostStepsPerFrame);
    }

    /// <summary>Forgets the time since the last call, for when the game was resting on purpose.</summary>
    public void SkipElapsedTime()
    {
        lastTimestamp = clock.GetTimestamp();
    }
}
