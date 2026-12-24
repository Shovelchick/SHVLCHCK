namespace Shvlchck.Engine.Tests;

/// <summary>A clock that moves only when a test tells it to.</summary>
internal sealed class FakeClock(long ticksPerSecond = 10_000_000) : TimeProvider
{
    private long timestamp = 123_456;

    public override long TimestampFrequency => ticksPerSecond;

    public override long GetTimestamp()
    {
        return timestamp;
    }

    public void AdvanceTicks(long ticks)
    {
        timestamp += ticks;
    }

    public void AdvanceSeconds(double seconds)
    {
        AdvanceTicks((long)Math.Round(seconds * ticksPerSecond));
    }
}
