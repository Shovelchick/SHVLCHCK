using System.Text.Json.Nodes;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.MarbleRun.Tests.Courses;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>Mistakes in the data about the goal of the game, and what their error messages say.</summary>
public sealed class GameDataMistakeTests
{
    private const string CourseFileName = "courses/test-course.json";

    [Theory]
    [InlineData("start")]
    [InlineData("finish")]
    public void ACourseWithoutAStartOrAFinishSaysHowToFixIt(string property)
    {
        using TemporaryDataFolder folder = new();
        JsonObject course = JsonNode.Parse(folder.Read(CourseFileName))!.AsObject();
        Assert.True(course.Remove(property));
        folder.Write(CourseFileName, course.ToJsonString());
        using GameData data = GameData.OpenFolder(folder.Path);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Course.Load(data, CourseFileName));

        Assert.Contains("test-course.json", error.Message);
        Assert.Contains($"'{property}' is missing.", error.Message);
        Assert.Contains("Add it to the file.", error.Message);
    }

    [Theory]
    [InlineData(1, 1, "The finish covers column 1 of row 0, where the ground is not flat or not as high as beside it.")]
    [InlineData(2, 2, "The finish covers column 3 of row 0, where the ground is not flat or not as high as beside it.")]
    [InlineData(5, 2, "The finish is in column 5 of row 0, which is in the pit.")]
    [InlineData(6, 2, "The finish covers column 7 of row 0, where the ground is not flat or not as high as beside it.")]
    public void AFinishNeedsFlatGroundThatIsNoPit(int column, int columns, string message)
    {
        CourseFile file = CourseFiles.Create("0 0^1 1 2 2 -5 0").WithPit(-5).WithFinish(column, 0, columns);

        AssertIsMistake(file, message);
    }

    [Fact]
    public void TheStartAndSolidPiecesCannotBeInThePit()
    {
        CourseFile file = CourseFiles.Create("0 0 -5").WithPit(-5);

        AssertIsMistake(file.WithStart(2, 0), "The start is in column 2 of row 0, which is in the pit.");
        AssertIsMistake(file.WithBumper(2, 0), "Bumper 0 is in column 2 of row 0, which is in the pit.");
        AssertIsMistake(file.WithLooseMarble(2, 0), "Loose marble 0 is in column 2 of row 0, which is in the pit.");
    }

    /// <summary>The marble has to fit where it returns to. A picture is only looked at.</summary>
    [Fact]
    public void OnlySceneryMayStandOnACheckpointOrTheFinish()
    {
        CourseFile file = CourseFiles.Create("0 0 0 0").WithCheckpoint(1, 0).WithFinish(2, 0, columns: 2);

        AssertIsMistake(file.WithBumper(1, 0), "Bumper 0 is in column 1 of row 0, which belongs to checkpoint 0.");
        AssertIsMistake(file.WithLooseMarble(3, 0), "Loose marble 0 is in column 3 of row 0, which belongs to the finish.");
        Assert.Single(file.WithScenery(3, 0, "tree").Build().Scenery);
    }

    [Fact]
    public void TheGameNeedsAtLeastOneCourse()
    {
        using TemporaryDataFolder folder = new();
        folder.Write("rules.json", """{ "formatVersion": 2, "courses": [], "secondsBeforeGoingOn": 0.5, "zoneHeight": 3 }""");

        ShvlchckException error = AssertTheGameDoesNotStart(folder);

        Assert.Contains("rules.json: 'courses' is empty. Name at least one course", error.Message);
    }

    /// <summary>It would be an error only when the name is drawn, so the game looks at it when it starts.</summary>
    [Fact]
    public void ACourseNameNeedsCharactersThatTheFontHas()
    {
        using TemporaryDataFolder folder = new();
        folder.Write(CourseFileName, folder.Read(CourseFileName).Replace("Test Course", "Caf\u00e9", StringComparison.Ordinal));

        ShvlchckException error = AssertTheGameDoesNotStart(folder);

        Assert.Contains($"{CourseFileName}: The font does not have all characters of \"Caf\u00e9\".", error.Message);
    }

    [Fact]
    public void AMenuTextNeedsCharactersThatTheFontHas()
    {
        using TemporaryDataFolder folder = new();
        folder.Write("menus.json", folder.Read("menus.json").Replace("Try again", "Encore une fois, \u00e9videmment", StringComparison.Ordinal));

        ShvlchckException error = AssertTheGameDoesNotStart(folder);

        Assert.Contains("menus.json: The font does not have all characters", error.Message);
    }

    [Fact]
    public void OnlyTheGameAddsTheLinesThatStartACourse()
    {
        using TemporaryDataFolder folder = new();
        folder.Write("menus.json", folder.Read("menus.json").Replace("\"quit\"", "\"startCourse\"", StringComparison.Ordinal));

        ShvlchckException error = AssertTheGameDoesNotStart(folder);

        Assert.Contains("menus.json: The screen \"Marble Run\" uses 'startCourse'", error.Message);
    }

    private static ShvlchckException AssertTheGameDoesNotStart(TemporaryDataFolder folder)
    {
        using GameData data = GameData.OpenFolder(folder.Path);
        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => HeadlessGame.Start(start => new MarbleRunGame(start), data: data).Dispose());

        Assert.Equal(DataMistake.ErrorCode, error.Code);
        return error;
    }

    private static void AssertIsMistake(CourseFile file, string message)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => file.Build());

        Assert.Equal(DataMistake.ErrorCode, error.Code);
        Assert.Contains(message, error.Message);
    }
}
