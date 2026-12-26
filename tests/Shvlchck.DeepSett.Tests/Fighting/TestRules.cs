using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>
/// The numbers of the recordings, so that tuning the game does not break the tests of the rules. A test that needs other numbers
/// changes them here.
/// </summary>
internal static class TestRules
{
    public static RunRules Usual { get; } = Read();

    public static StepTimes Times { get; } = new(Arena.StepsPerSecond);

    /// <summary>Gets the usual numbers without the moment in which everything stands still after a blow, for counting steps.</summary>
    public static RunRules WithoutImpact { get; } = Usual.ChangeFight(fight => fight with { SecondsOfImpact = 0f });

    public static RunRules ChangeFight(this RunRules rules, Func<FightRules, FightRules> change)
    {
        return rules with { Fight = change(rules.Fight) };
    }

    public static RunRules ChangeEnemies(this RunRules rules, Func<EnemyRules, EnemyRules> change)
    {
        return rules with { Enemies = change(rules.Enemies) };
    }

    /// <summary>Changes what all kinds of enemy share, for every kind.</summary>
    public static RunRules ChangeEveryEnemy(this RunRules rules, Func<CommonEnemyRules, CommonEnemyRules> change)
    {
        return rules.ChangeEnemies(enemies => enemies with
        {
            Rat = enemies.Rat with { Common = change(enemies.Rat.Common) },
            Boar = enemies.Boar with { Common = change(enemies.Boar.Common) },
            Toad = enemies.Toad with { Common = change(enemies.Toad.Common) },
        });
    }

    /// <summary>Makes enemies that attack as soon as they may, for tests that wait for an attack.</summary>
    public static RunRules WithoutPauses(this RunRules rules)
    {
        SecondsRange none = new() { Least = 0f, Most = 0f };
        return rules.ChangeEveryEnemy(common => common with { Attack = common.Attack with { SecondsUntilNext = none } });
    }

    private static RunRules Read()
    {
        using GameData data = GameData.OpenFolder(TestData.Folder);
        return new RunRules(
            data.Read(WalkFile.FileName, WalkFile.Format), data.Read(FightFile.FileName, FightFile.Format), EnemiesFile.Read(data));
    }
}
