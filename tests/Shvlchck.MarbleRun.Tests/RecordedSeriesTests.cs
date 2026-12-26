using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Drawing;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>Plays one recorded game through three small courses, with everything that can happen on the way.</summary>
/// <remarks>
/// The courses and the numbers are in <c>Recordings/series</c>, so tuning the real game does not break it. Changing the physics
/// or the rules does. When the change is right, correct what is expected here.
/// </remarks>
public sealed class RecordedSeriesTests
{
    [Fact]
    public void ARecordedGameEndsTheWayItDidWhenItWasRecorded()
    {
        RecordedGame played = Play();

        Assert.Equal(
            [
                "course 1 Ready, checkpoint 0, falls 0",
                "course 1 Running, checkpoint 0, falls 0",
                "course 1 Finished, checkpoint 0, falls 0",
                "course 2 Ready, checkpoint 0, falls 0",
                "course 2 Running, checkpoint 0, falls 0",
                "course 2 Running, checkpoint 1, falls 0",
                "course 2 Running, checkpoint 1, falls 1",
                "course 2 Finished, checkpoint 1, falls 1",
                "course 3 Ready, checkpoint 0, falls 0",
                "course 3 Running, checkpoint 0, falls 0",
                "course 3 Lost, checkpoint 0, falls 0",
                "course 3 Ready, checkpoint 0, falls 0",
                "course 3 Running, checkpoint 0, falls 0",
                "course 3 Finished, checkpoint 0, falls 0",
            ],
            played.Story);
        Assert.Equal(["Title", "Courses", "Playing", "Finished", "Playing", "Finished", "Playing", "Lost", "Playing", "Finished"], played.Screens);
        Assert.Equal(1.8, played.SecondsLeft, 0.05);
        Assert.True(Vector3.Distance(new Vector3(7.997f, 0.5f, 1f), played.Place) < 0.01f, $"The marble is at {played.Place}.");
    }

    [Fact]
    public void EveryStepIsTheSameEachTime()
    {
        RecordedGame first = Play();
        RecordedGame second = Play();

        Assert.Equal(first.Steps, second.Steps);
        Assert.Equal(first.State, second.State);
    }

    [Fact]
    public void TheMeshesOfEachCourseAreFreedWhenTheNextOneStarts()
    {
        RecordedGame played = Play();

        Assert.Equal(3, played.Pictures.Count);
        Assert.Equal([true, true, false], played.WasDisposed);
    }

    private static RecordedGame Play()
    {
        using GameData data = GameData.OpenFolder(Path.Combine(TestData.Recordings, "series"));
        using HeadlessGame<MarbleRunGame> game = HeadlessGame.Start(start => new MarbleRunGame(start), data: data);
        List<string> story = [];
        List<string> steps = [];
        List<string> screens = [game.Game.Flow.Screen.ToString()];
        List<CoursePicture> pictures = [];

        game.Play(File.ReadAllText(Path.Combine(TestData.Recordings, "three-courses.txt")), afterStep: () =>
        {
            CourseSeries series = game.Game.Series;
            CourseAttempt attempt = series.Attempt;
            string now = $"course {series.Index + 1} {attempt.State}, checkpoint {attempt.CheckpointsReached}, falls {attempt.Run.FallCount}";

            if (story.Count == 0 || story[^1] != now)
            {
                story.Add(now);
            }

            if (screens[^1] != game.Game.Flow.Screen.ToString())
            {
                screens.Add(game.Game.Flow.Screen.ToString());
            }

            if (!pictures.Contains(game.Game.Picture!))
            {
                pictures.Add(game.Game.Picture!);
            }

            steps.Add($"{now} {attempt.Run.Marble.Position:R} {attempt.SecondsLeft:R}");
        });

        return new RecordedGame(
            story,
            steps,
            game.GetState().ToJson(),
            pictures,
            [.. pictures.Select(picture => picture.IsDisposed)],
            screens,
            game.Game.Series.Attempt.SecondsLeft,
            game.Game.Run.Marble.Position);
    }

    /// <summary>What was seen while the recording was played.</summary>
    private sealed record RecordedGame(
        IReadOnlyList<string> Story,
        IReadOnlyList<string> Steps,
        string State,
        IReadOnlyList<CoursePicture> Pictures,
        IReadOnlyList<bool> WasDisposed,
        IReadOnlyList<string> Screens,
        double SecondsLeft,
        Vector3 Place);
}
