using System.Text.Json;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>An assistant that cannot see the picture has to understand a fight from the report alone.</summary>
public sealed class FightReportTests
{
    [Fact]
    public void TheSurroundingsAreDrawnWithACharacterForEachTile()
    {
        AreaRun run = Arena.Start(
            TestRules.Usual,
            "...r..",
            ".#....",
            "..S.b.",
            "~~..t.");

        IReadOnlyList<string> rows = FightReport.DrawSurroundings(run);

        Assert.Equal(13, rows.Count);
        Assert.All(rows, row => Assert.Equal(21, row.Length));
        Assert.Equal(
            ["...r..", ".#....", "..@.b.", "~~..t."], rows.Select(row => row.Trim()).Where(row => row.Length > 0));
    }

    [Fact]
    public void ItSaysWhoIsAboutToAttackAndWhen()
    {
        AreaRun run = Arena.Start(TestRules.Usual.WithoutPauses(), "..S..r..");
        run.PlayUntil(() => run.Has(FightEventKind.EnemyWarned));
        run.Play(5);

        JsonElement report = Read(run);

        JsonElement rat = Assert.Single(report.GetProperty("enemies").EnumerateArray());
        Assert.Equal(("rat", "warning"), (rat.GetProperty("kind").GetString(), rat.GetProperty("state").GetString()));
        Assert.Equal(run.Enemies.All[0].StepsUntilAttack, rat.GetProperty("stepsUntilAttack").GetInt32());
        Assert.Equal(TestRules.Usual.Fight.MostHits, report.GetProperty("hitsLeft").GetInt32());
        Assert.Empty(report.GetProperty("events").EnumerateArray());
        Assert.Equal("enemyWarned", report.GetProperty("recentEvents").EnumerateArray().Last().GetProperty("kind").GetString());
    }

    [Fact]
    public void ItSaysWhetherASwingWouldHit()
    {
        Assert.True(IsInReach("Sr..."));
        Assert.False(IsInReach("S..r."));

        static bool IsInReach(string row)
        {
            JsonElement report = Read(Arena.Start(TestRules.Usual.ChangeFight(fight => fight with
            {
                Swing = fight.Swing with { TilesBehind = 2f },
            }), row));
            return Assert.Single(report.GetProperty("enemies").EnumerateArray()).GetProperty("isInReachOfSwing").GetBoolean();
        }
    }

    [Fact]
    public void ItListsSpitThatFlies()
    {
        AreaRun run = Arena.Start(TestRules.Usual.WithoutPauses(), "S...t...");
        run.PlayUntil(() => run.Spits.All.Count > 0);

        JsonElement spit = Assert.Single(Read(run).GetProperty("spits").EnumerateArray());

        Assert.Equal(1, spit.GetProperty("fromEnemy").GetInt32());
        Assert.True(spit.GetProperty("direction").GetProperty("x").GetSingle() < -0.9f);
        Assert.Contains(FightReport.DrawSurroundings(run), row => row.Contains('*', StringComparison.Ordinal) || row.Contains('t', StringComparison.Ordinal));
    }

    [Fact]
    public void TheReportOfTheGameHoldsTheFight()
    {
        using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start));
        game.Play("press menu-select\npress swing");

        using JsonDocument report = JsonDocument.Parse(game.GetState().ToJson());

        Assert.Equal("swing", report.RootElement.GetProperty("action").GetString());
        Assert.Equal(game.Game.Run.Enemies.All.Count, report.RootElement.GetProperty("enemies").GetArrayLength());
        Assert.Equal(13, report.RootElement.GetProperty("surroundings").GetProperty("rows").GetArrayLength());
    }

    private static JsonElement Read(AreaRun run)
    {
        GameState state = new();
        FightReport.Add(state, run);
        using JsonDocument document = JsonDocument.Parse(state.ToJson());
        return document.RootElement.Clone();
    }
}
