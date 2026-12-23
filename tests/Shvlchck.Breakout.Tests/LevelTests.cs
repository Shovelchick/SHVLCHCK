using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

public sealed class LevelTests
{
    [Fact]
    public void EachLetterBecomesABrickInItsPlace()
    {
        IReadOnlyList<Brick> bricks = TestFiles.CreateLevel("a............", "............b").CreateBricks();

        Assert.Equal(2, bricks.Count);
        Assert.Equal(new Box(-13f, 4.5f, -11f, 5.5f), bricks[0].Box);
        Assert.Equal(new Box(11f, 3.5f, 13f, 4.5f), bricks[1].Box);
        Assert.Equal([1, 2], bricks.Select(brick => brick.HitsLeft));
    }

    [Fact]
    public void AnUnknownLetterIsReportedWithItsRow()
    {
        string message = GetMistake(TestFiles.CreateLevelFile("a............", "....x........"));

        Assert.Equal("BREAKOUT1: test.json: 'rows[1]' uses 'x', but bricks.json has no brick with that letter. It has a, b.", message);
    }

    [Fact]
    public void ALevelWithoutBricksIsReported()
    {
        Assert.Contains("has no bricks", GetMistake(TestFiles.CreateLevelFile(".............")));
    }

    [Fact]
    public void TooManyRowsAreReported()
    {
        LevelFile file = TestFiles.CreateLevelFile([.. Enumerable.Repeat("a............", TestFiles.Field.MostRows + 1)]);

        Assert.Contains("has 10 rows, but only 9 fit", GetMistake(file));
    }

    [Fact]
    public void ARowWithTheWrongLengthIsReported()
    {
        Assert.Equal(
            "BREAKOUT1: test.json: 'rows[1]' has 5 characters, but 'brickColumns' in field.json is 13. Each row needs exactly that many.",
            GetMistake(TestFiles.CreateLevelFile("a............", "aaaaa")));
    }

    [Fact]
    public void AFastestSpeedBelowTheFirstSpeedIsReported()
    {
        Assert.Contains("'fastestBallSpeed'", GetMistake(TestFiles.CreateLevelFile("a............") with { FastestBallSpeed = 2f }));
    }

    [Fact]
    public void TwoBricksWithTheSameLetterAreReported()
    {
        BricksFile bricks = new()
        {
            Types = TestFiles.Bricks.Types.Append(new("copy", TestFiles.Bricks.Types["weak"])).ToDictionary(),
        };

        ShvlchckException exception = Assert.Throws<ShvlchckException>(
            () => Level.Create("test.json", TestFiles.CreateLevelFile("a............"), bricks, TestFiles.Field));
        Assert.Contains("'copy' has the letter 'a', which another brick already has", exception.Message);
    }

    private static string GetMistake(LevelFile file)
    {
        return Assert.Throws<ShvlchckException>(() => Level.Create("test.json", file, TestFiles.Bricks, TestFiles.Field)).Message;
    }
}
