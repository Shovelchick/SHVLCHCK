using System.Diagnostics;

namespace Shvlchck.Samples.ManySprites;

/// <summary>Measures how fast pictures are drawn and how much garbage that makes, and prints it once a second.</summary>
/// <remarks>It uses the real clock, which a game's rules must never do. Measuring is the one reason for it.</remarks>
internal sealed class SpeedMeter(string subject)
{
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private TimeSpan reportStart;
    private TimeSpan lastPicture;
    private TimeSpan longestPicture;
    private long allocatedAtStart = GC.GetAllocatedBytesForCurrentThread();
    private int pictureCount;

    /// <summary>Call this once for every picture.</summary>
    public void CountPicture()
    {
        TimeSpan now = clock.Elapsed;
        TimeSpan pictureTime = now - lastPicture;
        lastPicture = now;
        longestPicture = pictureTime > longestPicture ? pictureTime : longestPicture;
        pictureCount++;

        if (now - reportStart >= TimeSpan.FromSeconds(1))
        {
            Report(now - reportStart);
            StartReport(now);
        }
    }

    private void Report(TimeSpan duration)
    {
        double picturesPerSecond = pictureCount / duration.TotalSeconds;
        long garbagePerPicture = (GC.GetAllocatedBytesForCurrentThread() - allocatedAtStart) / pictureCount;

        Console.WriteLine(
            $"{subject}: {picturesPerSecond:F0} pictures a second, longest {longestPicture.TotalMilliseconds:F1} ms, "
                + $"{garbagePerPicture} bytes of garbage for each picture");
    }

    /// <summary>Starts counting after the report is printed, because printing makes garbage of its own.</summary>
    private void StartReport(TimeSpan now)
    {
        reportStart = now;
        longestPicture = TimeSpan.Zero;
        pictureCount = 0;
        allocatedAtStart = GC.GetAllocatedBytesForCurrentThread();
    }
}
