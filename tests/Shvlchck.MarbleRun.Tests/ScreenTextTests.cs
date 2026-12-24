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
            Finished = "finished",
            NextCourse = "next course",
            AllFinished = "all finished",
            BeginAgain = "begin again",
            Lost = "lost",
            TryAgain = "try again",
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
        Assert.Equal(text, ScreenText.FormatTime(secondsLeft));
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
        Assert.Equal(new ScreenMessage(null, "ready"), ScreenText.GetMessage(series, Hud));

        Step(series, 1, Vector3.UnitX * 0.01f);
        Assert.Equal(default, ScreenText.GetMessage(series, Hud));

        Place(series, column: 1);
        Assert.Equal(new ScreenMessage(null, "checkpoint"), ScreenText.GetMessage(series, Hud));
        Step(series, 61, Vector3.Zero);
        Assert.Equal(default, ScreenText.GetMessage(series, Hud));

        Place(series, column: 3);
        Assert.Equal(new ScreenMessage("finished", "next course"), ScreenText.GetMessage(series, Hud));

        series.Step(Vector3.Zero, StepSeconds, goesOn: true);
        Step(series, 1, Vector3.UnitX * 0.01f);
        Place(series, column: 3);
        Assert.Equal(new ScreenMessage("all finished", "begin again"), ScreenText.GetMessage(series, Hud));
    }

    [Fact]
    public void TheMessageSaysWhenTheTimeHasRunOut()
    {
        CourseSeries series = CreateSeries();

        Step(series, 600, Vector3.UnitX * 0.01f);

        Assert.Equal(new ScreenMessage("lost", "try again"), ScreenText.GetMessage(series, Hud));
    }

    private static CourseSeries CreateSeries()
    {
        CourseFile file = CourseFiles.Create("0 0 0 0").WithCheckpoint(1, 0).WithFinish(3, 0) with { Seconds = 5f };
        Course course = file.Build();
        RulesFile rules = new() { Courses = [], SecondsBeforeNextCourse = 4f, ZoneHeight = 3f };
        return new CourseSeries([course, course], FeelFiles.Normal, rules);
    }

    private static void Place(CourseSeries series, int column)
    {
        series.Attempt.Run.Marble.Place(new Vector3((column * 2f) + 1f, 0.5f, 1f));
        Step(series, 1, Vector3.Zero);
    }

    private static void Step(CourseSeries series, int steps, Vector3 direction)
    {
        for (int step = 0; step < steps; step++)
        {
            series.Step(direction, StepSeconds, goesOn: false);
        }
    }
}
