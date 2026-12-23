using Shvlchck.Core;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Breakout.Tests;

/// <summary>Checks the data files that come with the game.</summary>
public sealed class GameDataTests : IDisposable
{
    private readonly GameData data = GameData.Open(typeof(BreakoutGame).Assembly);

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        Assert.Multiple(
            () => SavedSchema.AssertIsCurrent(RulesFile.Format.CreateSchema(), "games/Breakout/schemas/rules.schema.json"),
            () => SavedSchema.AssertIsCurrent(BricksFile.Format.CreateSchema(), "games/Breakout/schemas/bricks.schema.json"),
            () => SavedSchema.AssertIsCurrent(LevelFile.Format.CreateSchema(), "games/Breakout/schemas/level.schema.json"),
            () => SavedSchema.AssertIsCurrent(LookFile.Format.CreateSchema(), "games/Breakout/schemas/look.schema.json"));
    }

    [Fact]
    public void TheGameHasTheActionsThatItsCodeUses()
    {
        Assert.Equal(["launch", "move-left", "move-right"], data.ReadInputFile()!.Actions.Keys.Order());
    }

    [Fact]
    public void EveryLevelCanBeWon()
    {
        RulesFile rules = data.Read(RulesFile.FileName, RulesFile.Format);
        IReadOnlyList<Level> levels = Level.ReadAll(data, rules);
        Assert.True(levels.Count >= 3);

        Assert.All(levels, level => AssertCanBeWon(level, rules));
    }

    private static void AssertCanBeWon(Level level, RulesFile rules)
    {
        const int TenMinutes = 60 * 60 * 10;
        Match match = new([level], rules);

        for (int step = 0; step < TenMinutes && match.Phase != MatchPhase.GameWon; step++)
        {
            bool isReady = match.Phase == MatchPhase.ReadyToLaunch;
            match.Step(new PlayerMove(TargetX: Bot.ChooseTarget(match.Court, step), IsLaunchPressed: isReady), TestFiles.StepSeconds);
        }

        Assert.Equal(MatchPhase.GameWon, match.Phase);
        Assert.Equal(match.Court.Bricks.Sum(brick => brick.Type.Points), match.Score);
    }
}
