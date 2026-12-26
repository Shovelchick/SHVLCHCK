using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>Plays many fights with random input and in random areas, and checks in every step what must always be true.</summary>
public sealed class WholeFightTests
{
    private const string AllKinds = "rrrbbtt";

    private static readonly RunRules Rules = TestRules.Usual;

    /// <summary>However everybody is pushed, rolls, leaps and charges, nobody gets into a wall.</summary>
    [Fact]
    public void NobodyGetsIntoAWall()
    {
        Dictionary<FightEventKind, int> happened = [];

        PlayRandomFights(rounds: 40, stepsPerRound: 1500, (run, _) =>
        {
            AssertIsOutside(run, run.Hero.Feet, Rules.Walk.Box, "She");

            foreach (Enemy enemy in run.Enemies.All)
            {
                AssertIsOutside(run, enemy.Walker.Feet, Rules.Enemies.GetCommon(enemy.Kind).Walk.Box, $"The {enemy.Kind}");
            }

            foreach (FightEvent fightEvent in run.Events.Current)
            {
                happened[fightEvent.Kind] = happened.GetValueOrDefault(fightEvent.Kind) + 1;
            }
        });

        // Otherwise the fights would not have tried everything out.
        Assert.All(Enum.GetValues<FightEventKind>(), kind => Assert.True(happened.GetValueOrDefault(kind) >= 5, $"{kind} happened hardly ever."));
    }

    /// <summary>Whatever happens, nothing hurts her that did not warn long enough before.</summary>
    [Fact]
    public void NothingHurtsHerWithoutAWarning()
    {
        Dictionary<int, int> warnedInStep = [];
        int attacks = 0;
        int hits = 0;

        PlayRandomFights(rounds: 24, stepsPerRound: 1500, (run, isNew) =>
        {
            if (isNew)
            {
                warnedInStep.Clear();
                attacks = 0;
                hits = 0;
            }

            foreach (FightEvent fightEvent in run.Events.Current)
            {
                if (fightEvent.Kind == FightEventKind.EnemyWarned)
                {
                    warnedInStep[fightEvent.Enemy!.Value] = fightEvent.Step;
                }
                else if (fightEvent.Kind == FightEventKind.EnemyAttacked)
                {
                    attacks++;
                    Enemy enemy = run.Enemies.All.Single(enemy => enemy.Number == fightEvent.Enemy);
                    int stepsOfWarning = TestRules.Times.Count(Rules.Enemies.GetCommon(enemy.Kind).Attack.SecondsOfWarning);
                    Assert.True(warnedInStep.Remove(enemy.Number, out int step), "An enemy attacked without a warning.");
                    Assert.True(fightEvent.Step - step >= stepsOfWarning, $"The warning took only {fightEvent.Step - step} steps.");
                }
                else if (fightEvent.Kind is FightEventKind.HeroHurt or FightEventKind.HeroBeaten)
                {
                    hits++;
                }
            }

            Assert.InRange(hits, 0, attacks);
        });
    }

    [Fact]
    public void HitsAndEnemiesOnlyBecomeFewerUntilTheAreaStartsAgain()
    {
        (int Hits, int Enemies, int EnemyHits, int Beaten) before = default;

        PlayRandomFights(rounds: 24, stepsPerRound: 1500, (run, isNew) =>
        {
            (int Hits, int Enemies, int EnemyHits, int Beaten) now = (
                run.Hero.HitsLeft, run.Enemies.All.Count, run.Enemies.All.Sum(enemy => enemy.HitsLeft), run.BeatenCount);

            if (isNew || run.HasStartedAgain)
            {
                Assert.Equal((Rules.Fight.MostHits, AllKinds.Length), (now.Hits, now.Enemies));
            }
            else
            {
                int hurt = run.Count(FightEventKind.HeroHurt) + run.Count(FightEventKind.HeroBeaten);
                int enemiesHit = run.Count(FightEventKind.EnemyHit) + run.Count(FightEventKind.EnemyBeaten);
                Assert.Equal((before.Hits - hurt, before.EnemyHits - enemiesHit, before.Beaten), (now.Hits, now.EnemyHits, now.Beaten));
                Assert.InRange(hurt, 0, 1);
            }

            before = now;
        });
    }

    [Fact]
    public void TheSameSeedAndInputGiveTheSameFightAndAnotherSeedAnotherOne()
    {
        Assert.Equal(Record(seed: 5), Record(seed: 5));
        Assert.NotEqual(Record(seed: 5), Record(seed: 6));

        static List<(Vector2 Hero, Vector2 Enemies, int Events)> Record(int seed)
        {
            Area area = RandomArena.Draw(new Random(Seed: 9), wallShare: 0.15f, AllKinds);
            AreaRun run = Arena.Start(Rules, area, seed);
            Random input = new(Seed: 4);
            List<(Vector2 Hero, Vector2 Enemies, int Events)> moments = [];

            for (int step = 0; step < 1800; step++)
            {
                run.Step(ChooseInput(input));
                Vector2 enemies = run.Enemies.All.Aggregate(Vector2.Zero, (sum, enemy) => (sum * 1.1f) + enemy.Walker.Feet);
                moments.Add((run.Hero.Feet, enemies, run.Events.Current.Count));
            }

            return moments;
        }
    }

    /// <summary>Garbage in every step would make the game stutter when it is collected.</summary>
    [Fact]
    public void FightingMakesNoGarbage()
    {
        Area area = RandomArena.Draw(new Random(Seed: 12), wallShare: 0.1f, AllKinds);
        RunRules rules = Rules.ChangeFight(fight => fight with { MostHits = 1000 }).ChangeEveryEnemy(common => common with { MostHits = 1000 });
        AreaRun run = Arena.Start(rules, area);
        Random input = new(Seed: 13);
        Dictionary<FightEventKind, int> happened = [];
        run.Play(1200, afterStep: () => _ = run.Events.Current.Count);
        long garbage = 0;

        for (int step = 0; step < 2400; step++)
        {
            HeroInput next = ChooseInput(input);
            long before = GC.GetAllocatedBytesForCurrentThread();
            run.Step(next);
            garbage += GC.GetAllocatedBytesForCurrentThread() - before;

            foreach (FightEvent fightEvent in run.Events.Current)
            {
                happened[fightEvent.Kind] = happened.GetValueOrDefault(fightEvent.Kind) + 1;
            }
        }

        Assert.Equal(0, garbage);
        Assert.True(happened.Count >= 9, $"Only this happened: {string.Join(", ", happened.Keys)}.");
    }

    /// <summary>
    /// The fights must be possible to win with the reactions of a person, and somebody who only stands there must lose. The numbers are
    /// those of the recordings.
    /// </summary>
    [Fact]
    public void APracticedPlayerWinsAndSomebodyWhoDoesNothingLoses()
    {
        const int MostSteps = 60 * Arena.StepsPerSecond;

        for (int seed = 0; seed < 10; seed++)
        {
            Area area = Arena.Draw("........r.......", "................", "..S...##....b...", "......~~........", "........t...r...");
            AreaRun practiced = Arena.Start(Rules, area, seed);
            PracticedPlayer player = new(practiced, Rules.Walk.Box);
            AreaRun lazy = Arena.Start(Rules, area, seed);

            for (int step = 0; step < MostSteps && practiced.Enemies.All.Count > 0; step++)
            {
                practiced.Step(player.Choose());
            }

            // Whoever stands still outside of the sight of all enemies would never lose.
            lazy.Play(30, new HeroInput(new Vector2(1f, 0f)));
            lazy.PlayUntil(() => lazy.BeatenCount > 0, mostSteps: MostSteps);

            Assert.Empty(practiced.Enemies.All);
            Assert.Equal(0, practiced.BeatenCount);
        }
    }

    private static void PlayRandomFights(int rounds, int stepsPerRound, Action<AreaRun, bool> afterStep)
    {
        for (int round = 0; round < rounds; round++)
        {
            Random random = new(Seed: 1000 + round);
            Area area = RandomArena.Draw(random, wallShare: random.NextSingle() * 0.3f, AllKinds);
            AreaRun run = Arena.Start(Rules, area, seed: round);
            PracticedPlayer player = new(run, Rules.Walk.Box);
            afterStep(run, true);

            for (int step = 0; step < stepsPerRound; step++)
            {
                // In every other second somebody plays who knows how, because random keys alone hardly hit anybody.
                bool isPracticed = round % 2 == 0 && step / Arena.StepsPerSecond % 2 == 0;

                if (run.HasStartedAgain)
                {
                    player = new PracticedPlayer(run, Rules.Walk.Box);
                }

                run.Step(isPracticed ? player.Choose() : ChooseInput(random));
                afterStep(run, false);
            }
        }
    }

    private static HeroInput ChooseInput(Random random)
    {
        (float sin, float cos) = MathF.SinCos(random.Next(8) * MathF.PI / 4f);
        return new HeroInput(new Vector2(cos, sin), IsSwingPressed: random.Next(20) == 0, IsRollPressed: random.Next(60) == 0);
    }

    private static void AssertIsOutside(AreaRun run, Vector2 feet, BoxSize box, string who)
    {
        Assert.False(GroundCheck.IsInsideGround(run.Area.Map, box.TilesWide, box.TilesHigh, feet), $"{who} is in a wall at {feet}.");
    }
}
