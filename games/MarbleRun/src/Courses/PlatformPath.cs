using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>Where a platform is at each time. After its last stop it goes back to the first one, and begins again.</summary>
internal sealed class PlatformPath
{
    private readonly PlatformStop[] stops;

    /// <param name="stops">The places in order. There must be at least one.</param>
    public PlatformPath(IEnumerable<PlatformStop> stops)
    {
        this.stops = [.. stops];
        TotalSeconds = this.stops.Sum(stop => stop.WaitSeconds + stop.SecondsToNext);
    }

    /// <summary>Gets how long it takes until the platform is at its first stop again.</summary>
    public float TotalSeconds { get; }

    public Vector3 Start => stops[0].Place;

    /// <summary>Gets the height of its lowest stop.</summary>
    public float LowestHeight => stops.Min(stop => stop.Place.Y);

    /// <summary>Lets time pass. After the end, the time begins at 0 again.</summary>
    public float Advance(float time, float seconds)
    {
        float newTime = time + seconds;
        return newTime < TotalSeconds ? newTime : newTime - TotalSeconds;
    }

    /// <summary>Finds the place at a time from 0 to <see cref="TotalSeconds"/>.</summary>
    public Vector3 GetPlace(float time)
    {
        float timeLeft = time;

        for (int index = 0; index < stops.Length; index++)
        {
            PlatformStop stop = stops[index];

            if (timeLeft < stop.WaitSeconds)
            {
                return stop.Place;
            }

            timeLeft -= stop.WaitSeconds;

            if (timeLeft < stop.SecondsToNext)
            {
                Vector3 way = stops[(index + 1) % stops.Length].Place - stop.Place;
                return stop.Place + (way * StartAndStopGently(timeLeft / stop.SecondsToNext));
            }

            timeLeft -= stop.SecondsToNext;
        }

        return Start;
    }

    /// <summary>Turns even movement from 0 to 1 into one that is slow at both ends.</summary>
    private static float StartAndStopGently(float share)
    {
        return share * share * (3f - (2f * share));
    }
}

/// <summary>A place where a platform waits before it moves on.</summary>
internal readonly record struct PlatformStop(Vector3 Place, float WaitSeconds, float SecondsToNext);
