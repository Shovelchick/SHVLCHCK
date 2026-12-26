using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.MarbleRun.Tests.Courses;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>What the text on the screen says.</summary>
public sealed class ScreenTextTests
{
    private const float StepSeconds = 1f / 60f;

    private static readonly HudFile Hud = new()
    {
        Font = "fonts/plain.json",
        TextColor = Color.White,
        ShadowColor = Color.Black,
        WarningColor = Color.White,
        WarningSeconds = 10f,
        LineHeight = 0.05f,
        LargeLineHeight = 0.1f,
        CheckpointSeconds = 1f,
        Words = new HudWords
        {
            Ready = "ready",
            Checkpoint = "checkpoint",
        },
    };

    [Theory]
    [InlineData(125, "2:05")]
    [InlineData(60, "1:00")]
    [InlineData(59.5, "1:00")]
    [InlineData(59.0000001, "0:59")]
    [InlineData(0.01, "0:01")]
    [InlineData(0, "0:00")]
    public void TheTimeIsWrittenInMinutesAndSeconds(double secondsLeft, string text)
    {
        Assert.Equal(text, ScreenText.FormatTimeLeft(secondsLeft));
    }

    [Theory]
    [InlineData(0, "0:00.00")]
    [InlineData(9.999999, "0:10.00")]
    [InlineData(65.234, "1:05.23")]
    [InlineData(600, "10:00.00")]
    public void ABestTimeHasHundredths(double secondsUsed, string text)
    {
        Assert.Equal(text, ScreenText.FormatTime(secondsUsed));
    }

    [Fact]
    public void TheTitleHasTheNumberAndTheNameOfTheCourse()
    {
        Assert.Equal("1/2  Test", ScreenText.GetCourseTitle(CreateSeries()));
    }

    [Fact]
    public void TheMessageFollowsTheAttempt()
    {
        CourseSeries series = CreateSeries();
        Assert.Equal("ready", ScreenText.GetMessage(series.Attempt, Hud));

        Step(series, 1, Vector3.UnitX * 0.01f);
        Assert.Null(ScreenText.GetMessage(series.Attempt, Hud));

        Place(series, column: 1);
        Assert.Equal("checkpoint", ScreenText.GetMessage(series.Attempt, Hud));
        Step(series, 61, Vector3.Zero);
        Assert.Null(ScreenText.GetMessage(series.Attempt, Hud));

        // The menu says the rest.
        Place(series, column: 3);
        Assert.Equal(AttemptState.Finished, series.Attempt.State);
        Assert.Null(ScreenText.GetMessage(series.Attempt, Hud));
    }

    private static CourseSeries CreateSeries()
    {
        CourseFile file = CourseFiles.Create("0 0 0 0").WithCheckpoint(1, 0).WithFinish(3, 0) with { Seconds = 5f };
        Course course = file.Build();
        RulesFile rules = new() { Courses = [], SecondsBeforeGoingOn = 0.5f, ZoneHeight = 3f };
        return new CourseSeries([course, course], FeelFiles.Normal, rules);
    }

    private static void Place(CourseSeries series, int column)
    {
        series.Attempt.Run.Marble.PlaceAt(new Vector3((column * 2f) + 1f, 0.5f, 1f));
        Step(series, 1, Vector3.Zero);
    }

    private static void Step(CourseSeries series, int steps, Vector3 direction)
    {
        for (int step = 0; step < steps; step++)
        {
            series.Attempt.Step(direction, StepSeconds);
        }
    }
}
