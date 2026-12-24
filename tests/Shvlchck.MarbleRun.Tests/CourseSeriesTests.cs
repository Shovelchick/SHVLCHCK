using System.Numerics;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.MarbleRun.Tests.Courses;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>How one course follows the other, on two small courses.</summary>
public sealed class CourseSeriesTests
{
    private const float StepSeconds = 1f / 60f;

    private readonly CourseSeries series = new(
        [BuildCourse("First", seconds: 60f), BuildCourse("Second", seconds: 2f)],
        FeelFiles.Normal,
        new RulesFile { Courses = [], SecondsBeforeNextCourse = 4f, ZoneHeight = 3f });

    [Fact]
    public void TheNextCourseStartsByItselfAfterAFinish()
    {
        Finish();
        Assert.Equal(4d, series.SecondsUntilNextCourse);

        int steps = 0;
        SeriesEvent happened = SeriesEvent.None;

        while (happened != SeriesEvent.NewCourse && steps < 600)
        {
            happened = series.Step(Vector3.Zero, StepSeconds, goesOn: false);
            steps++;
        }

        Assert.InRange(steps, 239, 241);
        Assert.Equal((1, "Second", AttemptState.Ready), (series.Index, series.Attempt.Course.Name, series.Attempt.State));
        Assert.Null(series.SecondsUntilNextCourse);
    }

    [Fact]
    public void ThePlayerCanGoOnAtOnce()
    {
        Finish();

        SeriesEvent happened = series.Step(Vector3.Zero, StepSeconds, goesOn: true);

        Assert.Equal((SeriesEvent.NewCourse, 1), (happened, series.Index));
    }

    [Fact]
    public void GoingOnDoesNothingWhileACourseIsPlayed()
    {
        series.Step(Vector3.UnitX, StepSeconds, goesOn: false);

        SeriesEvent happened = series.Step(Vector3.UnitX, StepSeconds, goesOn: true);

        Assert.Equal((SeriesEvent.None, 0, AttemptState.Running), (happened, series.Index, series.Attempt.State));
    }

    [Fact]
    public void TheLastCourseStaysUntilThePlayerStartsOver()
    {
        Finish();
        series.Step(Vector3.Zero, StepSeconds, goesOn: true);
        Finish();
        Assert.True(series.IsAllFinished);
        Assert.Null(series.SecondsUntilNextCourse);

        for (int step = 0; step < 600; step++)
        {
            series.Step(Vector3.Zero, StepSeconds, goesOn: false);
        }

        Assert.Equal(1, series.Index);
        series.Step(Vector3.Zero, StepSeconds, goesOn: true);
        Assert.Equal((0, AttemptState.Ready, false), (series.Index, series.Attempt.State, series.IsAllFinished));
    }

    [Fact]
    public void AfterTheTimeRanOutThePlayerCanTryAgain()
    {
        Finish();
        series.Step(Vector3.Zero, StepSeconds, goesOn: true);

        for (int step = 0; step < 120; step++)
        {
            series.Step(Vector3.UnitZ * 0.01f, StepSeconds, goesOn: false);
        }

        Assert.Equal(AttemptState.Lost, series.Attempt.State);
        SeriesEvent happened = series.Step(Vector3.Zero, StepSeconds, goesOn: true);

        Assert.Equal(SeriesEvent.MarbleReturned, happened);
        Assert.Equal((1, AttemptState.Ready, 2d), (series.Index, series.Attempt.State, series.Attempt.SecondsLeft));
    }

    [Fact]
    public void AFallIsReportedSoThatTheCameraCanJump()
    {
        SeriesEvent happened = SeriesEvent.None;

        for (int step = 0; step < 600 && happened == SeriesEvent.None; step++)
        {
            happened = series.Step(Vector3.UnitZ, StepSeconds, goesOn: false);
        }

        Assert.Equal((SeriesEvent.MarbleReturned, 1), (happened, series.Attempt.Run.FallCount));
    }

    private static Course BuildCourse(string name, float seconds)
    {
        return (CourseFiles.Create("0 0 0 0").WithFinish(3, 0) with { Name = name, Seconds = seconds }).Build();
    }

    /// <summary>Puts the marble onto the finish of the course that is played now.</summary>
    private void Finish()
    {
        series.Step(Vector3.UnitX * 0.01f, StepSeconds, goesOn: false);
        series.Attempt.Run.Marble.Place(new Vector3(7f, 0.5f, 1f));
        series.Step(Vector3.Zero, StepSeconds, goesOn: false);
        Assert.Equal(AttemptState.Finished, series.Attempt.State);
    }
}
