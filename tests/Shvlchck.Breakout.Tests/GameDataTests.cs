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
            () => SavedSchema.AssertIsCurrent(RulesFile.Format.CreateSchema(), "games/Breakout/src/schemas/rules.schema.json"),
            () => SavedSchema.AssertIsCurrent(FieldFile.Format.CreateSchema(), "games/Breakout/src/schemas/field.schema.json"),
            () => SavedSchema.AssertIsCurrent(BricksFile.Format.CreateSchema(), "games/Breakout/src/schemas/bricks.schema.json"),
            () => SavedSchema.AssertIsCurrent(LevelFile.Format.CreateSchema(), "games/Breakout/src/schemas/level.schema.json"),
            () => SavedSchema.AssertIsCurrent(LookFile.Format.CreateSchema(), "games/Breakout/src/schemas/look.schema.json"),
            () => SavedSchema.AssertIsCurrent(MenusFile.Format.CreateSchema(), "games/Breakout/src/schemas/menus.schema.json"),
            () => SavedSchema.AssertIsCurrent(SoundsFile.Format.CreateSchema(), "games/Breakout/src/schemas/sounds.schema.json"),
            () => SavedSchema.AssertIsCurrent(SettingsFile.Format.CreateSchema(), "games/Breakout/src/schemas/settings.schema.json"));
    }

    [Fact]
    public void TheGameHasTheActionsThatItsCodeUses()
    {
        Assert.Equal(
            [
                "launch", "menu-back", "menu-click", "menu-down", "menu-left", "menu-right", "menu-select", "menu-up",
                "move-left", "move-right", "pause",
            ],
            data.ReadInputFile()!.Actions.Keys.Order());
    }

    [Fact]
    public void EveryLevelCanBeWon()
    {
        RulesFile rules = data.Read(RulesFile.FileName, RulesFile.Format);
        Field field = new(data.Read(FieldFile.FileName, FieldFile.Format), rules);
        IReadOnlyList<Level> levels = Level.ReadAll(data, rules, field);
        Assert.True(levels.Count >= 3);

        Assert.All(levels, level => AssertCanBeWon(level, rules, field));
    }

    private static void AssertCanBeWon(Level level, RulesFile rules, Field field)
    {
        const int TenMinutes = 60 * 60 * 10;
        Match match = new([level], rules, field);

        for (int step = 0; step < TenMinutes && match.Phase != MatchPhase.GameWon; step++)
        {
            bool isReady = match.Phase == MatchPhase.ReadyToLaunch;
            match.Step(new PlayerMove(TargetX: Bot.ChooseTarget(match.Court, field, step), IsLaunchPressed: isReady), TestFiles.StepSeconds);
        }

        Assert.Equal(MatchPhase.GameWon, match.Phase);
        Assert.Equal(match.Court.Bricks.Sum(brick => brick.Type.Points), match.Score);
    }
}
