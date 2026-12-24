using System.Diagnostics;

namespace Shvlchck.Engine;

/// <summary>Notices when the game's code never comes back, so that the run command always ends by itself.</summary>
/// <param name="onStuck">Called once, on another thread, when nothing has moved on for <see cref="MostSeconds"/>.</param>
internal sealed class StuckGameGuard(Action onStuck) : IDisposable
{
    /// <summary>Much longer than loading or one step takes in a working game, even on a slow computer.</summary>
    public const int MostSeconds = 30;

    private Timer? timer;
    private long progress;
    private long lastProgress;
    private int secondsWithoutProgress;

    /// <summary>Starts to look once a second.</summary>
    public void Start()
    {
        // Someone who looks for a mistake with a debugger may take as long as they want.
        if (!Debugger.IsAttached)
        {
            timer = new Timer(_ => Look(), null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
        }
    }

    /// <summary>Call this whenever something is done, such as a step.</summary>
    public void ReportProgress()
    {
        Interlocked.Increment(ref progress);
    }

    /// <summary>Looks whether something was done since the last look. The timer calls this once a second.</summary>
    internal void Look()
    {
        long currentProgress = Interlocked.Read(ref progress);
        secondsWithoutProgress = currentProgress == lastProgress ? secondsWithoutProgress + 1 : 0;
        lastProgress = currentProgress;

        if (secondsWithoutProgress == MostSeconds)
        {
            onStuck();
        }
    }

    public void Dispose()
    {
        timer?.Dispose();
    }
}
