using System.Globalization;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun;

/// <summary>A large line in the middle of the screen, and a small one under it. Either can be left out.</summary>
internal readonly record struct ScreenMessage(string? Title, string? Hint);

/// <summary>What the text on the screen says.</summary>
internal static class ScreenText
{
    /// <summary>Gets what stands at the top left, such as <c>1/3  First Roll</c>.</summary>
    public static string GetCourseTitle(CourseSeries series)
    {
        return $"{series.Index + 1}/{series.Count}  {series.Attempt.Course.Name}";
    }

    /// <summary>Writes the time that is left in minutes and seconds. A second that has begun counts as a whole one.</summary>
    public static string FormatTime(double secondsLeft)
    {
        // The small amount takes away what adding up many steps leaves over.
        int seconds = (int)Math.Ceiling(secondsLeft - 0.001);
        return string.Create(CultureInfo.InvariantCulture, $"{seconds / 60}:{seconds % 60:00}");
    }

    /// <summary>Gets what stands in the middle of the screen now.</summary>
    public static ScreenMessage GetMessage(CourseSeries series, HudFile hud)
    {
        CourseAttempt attempt = series.Attempt;
        HudWords words = hud.Words;

        return attempt.State switch
        {
            AttemptState.Ready => new ScreenMessage(null, words.Ready),
            AttemptState.Lost => new ScreenMessage(words.Lost, words.TryAgain),
            AttemptState.Finished => series.IsAllFinished
                ? new ScreenMessage(words.AllFinished, words.BeginAgain)
                : new ScreenMessage(words.Finished, words.NextCourse),
            _ => attempt.SecondsSinceCheckpoint < hud.CheckpointSeconds
                ? new ScreenMessage(null, words.Checkpoint)
                : default,
        };
    }
}
