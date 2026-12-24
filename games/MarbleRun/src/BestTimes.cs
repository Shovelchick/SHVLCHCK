using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun;

/// <summary>The player's best time for each course, which is still there after a restart.</summary>
/// <remarks>A course is known by the name of its file, so its name on the screen and its place in the order can change.</remarks>
internal sealed class BestTimes
{
    private readonly SafePlayerFiles files;
    private readonly Dictionary<string, double> secondsByCourse;

    public BestTimes(SafePlayerFiles files)
    {
        this.files = files;
        secondsByCourse = new Dictionary<string, double>(
            files.Read(BestTimesFile.FileName, BestTimesFile.Format)?.Seconds ?? new Dictionary<string, double>(),
            StringComparer.Ordinal);
    }

    /// <summary>Gives the best time in seconds, or null when the course was never finished.</summary>
    /// <param name="courseFileName">The course's file, such as <c>courses/first-roll.json</c>.</param>
    public double? Get(string courseFileName)
    {
        return secondsByCourse.TryGetValue(courseFileName, out double seconds) ? seconds : null;
    }

    /// <summary>Keeps a time if it is the best one for its course.</summary>
    /// <returns>Whether it is. The first time always is.</returns>
    public bool Offer(string courseFileName, double seconds)
    {
        if (Get(courseFileName) <= seconds)
        {
            return false;
        }

        secondsByCourse[courseFileName] = seconds;
        files.Write(BestTimesFile.FileName, new BestTimesFile { Seconds = secondsByCourse }, BestTimesFile.Format);
        return true;
    }
}
