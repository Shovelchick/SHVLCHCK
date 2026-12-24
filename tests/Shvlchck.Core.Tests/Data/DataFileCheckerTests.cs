using System.Text;
using Shvlchck.Core.Data;

namespace Shvlchck.Core.Tests.Data;

/// <summary>Breaks a good file in one way at a time, and looks at the message.</summary>
public sealed class DataFileCheckerTests
{
    private static readonly DataFileIndex OtherFiles = new(["art/wall.png", "levels/first.json"]);

    [Fact]
    public void AGoodFileHasNoProblems()
    {
        Assert.Empty(Check(LevelFile.Good));
    }

    [Fact]
    public void ValuesThatCanBeLeftOutCanAlsoBeThere()
    {
        Assert.Empty(Check(LevelFile.Good.Replace("\"lives\": 3", "\"lives\": 3, \"hint\": \"Aim left\", \"timeLimit\": 60")));
    }

    [Theory]
    [InlineData("\"lives\": 3", "\"lives\": \"3\"", 7, "'lives' is \"3\". It must be a whole number from 1 to 9. Remove the quotes")]
    [InlineData("\"lives\": 3", "\"lives\": \"many\"", 7, "'lives' is \"many\". It must be a whole number from 1 to 9. Write a number")]
    [InlineData("\"lives\": 3", "\"lives\": 10", 7, "'lives' is 10. It must be a whole number from 1 to 9. Use 9 or less.")]
    [InlineData("\"lives\": 3", "\"lives\": 0", 7, "Use 1 or more.")]
    [InlineData("\"lives\": 3", "\"lives\": 2.5", 7, "'lives' is 2.5. It must be a whole number from 1 to 9. Write it without")]
    [InlineData("\"lives\": 3", "\"lives\": null", 7, "'lives' is null. It must be a whole number from 1 to 9. Give it a value.")]
    [InlineData("\"lives\": 3", "\"lives\": [3]", 7, "'lives' is a list in [ ]. It must be a whole number")]
    [InlineData("\"ballSpeed\": 7.5", "\"ballSpeed\": 0.1", 6, "'ballSpeed' is 0.1. It must be a number, 0.5 or more. Use 0.5 or more.")]
    [InlineData("\"ballSpeed\": 7.5", "\"ballSpeed\": 1e999", 6, "'ballSpeed' is 1e999. It must be a number, 0.5 or more. Use 3.40")]
    [InlineData("\"isSecret\": false", "\"isSecret\": \"no\"", 5, "'isSecret' is \"no\". It must be true or false. Write true or false")]
    [InlineData("\"name\": \"First\"", "\"name\": 1", 4, "'name' is 1. It must be one word with a capital letter. Put the text")]
    [InlineData("\"name\": \"First\"", "\"name\": \"first one\"", 4, "'name' is \"first one\". It must be one word with a capital")]
    [InlineData("\"name\": \"First\"", "\"name\": \"First\\n\"", 4, "It must be one word with a capital letter.")]
    [InlineData("\"mood\": \"veryCalm\"", "\"mood\": \"verycalm\"", 8, "one of these names: \"veryCalm\", \"tense\". Did you mean \"veryCalm\"?")]
    [InlineData("\"mood\": \"veryCalm\"", "\"mood\": \"angry\"", 8, "Use one of those names.")]
    [InlineData("\"mood\": \"veryCalm\"", "\"mood\": 0", 8, "Write one of the names in double quotes.")]
    [InlineData("art/wall.png", "art/wal.png", 9, "There is no data file 'art/wal.png'. Did you mean 'art/wall.png'?")]
    [InlineData("art/wall.png", "art/Wall.png", 9, "Use 'art/wall.png'.")]
    [InlineData("art/wall.png", "levels/first.json", 9, "Name a file that ends in .png.")]
    [InlineData("#2B2b2b80", "#2b2b2", 10, "'background' is \"#2b2b2\". It must be a color such as \"#2b2b2b\"")]
    [InlineData("#2B2b2b80", "2b2b2b", 10, "It must be a color such as \"#2b2b2b\"")]
    [InlineData("#2B2b2b80", "red", 10, "It must be a color such as \"#2b2b2b\"")]
    [InlineData("\"#2B2b2b80\"", "[43, 43, 43]", 10, "'background' is a list in [ ]. It must be a color")]
    [InlineData("\"hits\": 2", "\"hits\": 0", 13, "'bricks[1].hits' is 0. It must be a whole number, 1 or more.")]
    [InlineData("\"hits\": 2", "\"hit\": 2", 13, "There is no value named \"hit\" in 'bricks[1]'. Did you mean \"hits\"?")]
    [InlineData(", \"hits\": 2", "", 13, "'bricks[1].hits' is missing. It must be a whole number, 1 or more. Add it to the group")]
    [InlineData("\"silver\": 200", "\"silver\": -1", 15, "'scores.silver' is -1. It must be a whole number, 0 or more.")]
    [InlineData("\"silver\": 200", "\"gold\": 200", 15, "'scores.gold' is already on line 15. Remove one of them.")]
    [InlineData("{ \"gold\": 300, \"silver\": 200 }", "[300]", 15, "It must be a group of named values in { }. Put {")]
    [InlineData("{ \"color\": \"red\", \"hits\": 1 }", "1", 12, "'bricks[0]' is 1. It must be a group of values in { }.")]
    [InlineData("\"lives\": 3,", "", 1, "'lives' is missing. It must be a whole number from 1 to 9. Add it to the file.")]
    [InlineData("\"lives\"", "\"Lives\"", 7, "There is no value named \"Lives\". Did you mean \"lives\"?")]
    [InlineData("\"lives\": 3", "\"lives\": 3, \"weather\": 1", 7, "There is no value named \"weather\". Remove it, or check its spelling.")]
    [InlineData("\"lives\": 3", "\"lives\": 3, \"name\": \"Second\"", 7, "'name' is already on line 4.")]
    [InlineData("level.schema.json", "brick.schema.json", 2, "It must be the path to level.schema.json.")]
    [InlineData("\"formatVersion\": 2,", "", 1, "'formatVersion' is missing. It must be 2.")]
    [InlineData("\"formatVersion\": 2", "\"formatVersion\": \"2\"", 3, "'formatVersion' is \"2\". It must be 2. Write 2.")]
    [InlineData("\"formatVersion\": 2", "\"formatVersion\": 3", 3, "'formatVersion' is 3. It must be 2. The file was made for a newer")]
    [InlineData("\"formatVersion\": 2", "\"formatVersion\": 1", 3, "'formatVersion' is 1. It must be 2. The file was made for an older")]
    public void OneMistakeGivesOneMessage(string good, string bad, int expectedLine, string expectedMessage)
    {
        DataProblem problem = Assert.Single(Check(Break(good, bad)));

        Assert.Equal("level.json", problem.FileName);
        Assert.Equal(expectedLine, problem.Line);
        Assert.Contains(expectedMessage, problem.Message);
    }

    [Fact]
    public void AListWhereAGroupShouldBeIsExplained()
    {
        DataProblem problem = Assert.Single(Check("[]"));

        Assert.Contains("The whole file must be a group of values.", problem.Message);
    }

    [Fact]
    public void AllMistakesAreListedInTheOrderOfTheirLines()
    {
        string bad = Break("\"First\"", "7").Replace("\"lives\": 3", "\"lifes\": 3").Replace("\"hits\": 2", "\"hits\": \"2\"");

        Assert.Equal([4, 7, 13], Check(bad).Select(problem => problem.Line));
    }

    [Fact]
    public void AWrongFormatVersionHidesTheOtherMistakes()
    {
        string bad = Break("\"formatVersion\": 2", "\"formatVersion\": 3").Replace("\"lives\": 3", "\"hearts\": 3");

        Assert.Single(Check(bad));
    }

    [Fact]
    public void AByteOrderMarkIsAccepted()
    {
        Assert.Empty(Check([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(LevelFile.Good)]));
    }

    [Fact]
    public void WindowsLineEndingsGiveTheSameLines()
    {
        string bad = Break("\"lives\": 3", "\"lives\": 10").ReplaceLineEndings("\r\n");

        Assert.Equal(7, Assert.Single(Check(bad)).Line);
    }

    [Fact]
    public void AFileInAnotherEncodingIsExplained()
    {
        Assert.Contains("encoding UTF-8", Assert.Single(Check([0xFF, 0xFE, .. Encoding.Unicode.GetBytes("{}")])).Message);
    }

    [Fact]
    public void AHugeFileIsRefusedBeforeItIsRead()
    {
        Assert.Contains("larger than 16 MB", Assert.Single(Check(new byte[DataFileChecker.LargestFile + 1])).Message);
    }

    [Fact]
    public void AProblemShowsTheFileAndTheLine()
    {
        Assert.Equal("a.json, line 3: Broken.", new DataProblem("a.json", 3, "Broken.").ToString());
        Assert.Equal("a.json: Broken.", new DataProblem("a.json", null, "Broken.").ToString());
    }

    private static string Break(string good, string bad)
    {
        Assert.Contains(good, LevelFile.Good);
        return LevelFile.Good.Replace(good, bad);
    }

    private static IReadOnlyList<DataProblem> Check(string json)
    {
        return Check(Encoding.UTF8.GetBytes(json));
    }

    private static IReadOnlyList<DataProblem> Check(byte[] contents)
    {
        return DataFileChecker.Check(contents, "level.json", LevelFile.Format.Shape, OtherFiles);
    }
}
