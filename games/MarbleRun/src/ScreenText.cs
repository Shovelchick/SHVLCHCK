using System.Globalization;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun;

/// <summary>What the text on the screen says.</summary>
internal static class ScreenText
{
    /// <summary>Takes away what adding up many steps leaves over.</summary>
    private const double Rest = 0.001;

    /// <summary>Gets what stands at the top left, such as <c>1/3  First Roll</c>.</summary>
    public static string GetCourseTitle(CourseSeries series)
    {
        return $"{series.Index + 1}/{series.Count}  {series.Attempt.Course.Name}";
    }

    /// <summary>
    /// Counts the seconds that the clock on the screen shows. One that has begun counts as a whole one.
    /// </summary>
    public static int CountSecondsLeft(double secondsLeft)
    {
        return (int)Math.Ceiling(secondsLeft - Rest);
    }

    /// <summary>Writes the time that is left in minutes and seconds. A second that has begun counts as a whole one.</summary>
    public static string FormatTimeLeft(double secondsLeft)
    {
        int seconds = CountSecondsLeft(secondsLeft);
        return string.Create(CultureInfo.InvariantCulture, $"{seconds / 60}:{seconds % 60:00}");
    }

    /// <summary>Writes the time that a course took, such as <c>1:05.23</c>. It is exact enough to tell two steps apart.</summary>
    public static string FormatTime(double secondsUsed)
    {
        int hundredths = (int)Math.Floor((secondsUsed + Rest) * 100d);
        return string.Create(
            CultureInfo.InvariantCulture, $"{hundredths / 6000}:{hundredths / 100 % 60:00}.{hundredths % 100:00}");
    }

    /// <summary>Gets what stands in the middle of the screen while playing, or null.</summary>
    public static string? GetMessage(CourseAttempt attempt, HudFile hud)
    {
        if (attempt.State == AttemptState.Ready)
        {
            return hud.Words.Ready;
        }

        return attempt.State == AttemptState.Running && attempt.SecondsSinceCheckpoint < hud.CheckpointSeconds
            ? hud.Words.Checkpoint
            : null;
    }
}
