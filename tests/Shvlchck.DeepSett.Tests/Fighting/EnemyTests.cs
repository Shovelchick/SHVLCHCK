using System.Numerics;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>How the three kinds of enemy behave, and what happens between them and the hero.</summary>
public sealed class EnemyTests
{
    private static readonly RunRules Rules = TestRules.WithoutImpact.WithoutPauses();
    private static readonly Vector2 Right = new(1f, 0f);
    private static readonly Vector2 Up = new(0f, 1f);

    /// <summary>
    /// The heart of a fair fight: the warning takes as long as its number says, the enemy stands still meanwhile, and in its last part
    /// it does not aim anymore.
    /// </summary>
    [Theory]
    [InlineData('r')]
    [InlineData('b')]
    [InlineData('t')]
    public void EveryAttackComesAfterAWarning(char kind)
    {
        AreaRun run = StartBeside(kind);
        Enemy enemy = Assert.Single(run.Enemies.All);
        AttackRules attack = GetRules(enemy.Kind).Attack;
        run.PlayUntil(() => run.Has(FightEventKind.EnemyWarned));
        Vector2 place = enemy.Walker.Feet;
        List<Vector2> aims = [];

        // She runs past it, so that it has to turn while it still aims.
        int steps = run.PlayUntil(
            () =>
            {
                if (enemy.State == EnemyState.Warning)
                {
                    Assert.InRange(Vector2.Distance(place, enemy.Walker.Feet), 0f, 0.2f);
                    aims.Add(enemy.Aim);
                }

                return run.Has(FightEventKind.EnemyAttacked);
            },
            new HeroInput(Up));

        Assert.Equal(TestRules.Times.Count(attack.SecondsOfWarning), steps);
        int stepsWithoutAiming = TestRules.Times.Count(attack.SecondsWithoutAiming);
        Assert.Single(aims.TakeLast(stepsWithoutAiming).Distinct());
        Assert.True(aims.Distinct().Count() > 5);
        Assert.Equal(aims[^1], enemy.Aim);
    }

    [Theory]
    [InlineData('r')]
    [InlineData('b')]
    [InlineData('t')]
    public void AnAttackHurtsHerWhenSheDoesNothing(char kind)
    {
        AreaRun run = StartBeside(kind);
        run.PlayUntil(() => run.Has(FightEventKind.EnemyAttacked));

        run.PlayUntil(() => run.Has(FightEventKind.HeroHurt), mostSteps: 90);

        Assert.Equal(Rules.Fight.MostHits - 1, run.Hero.HitsLeft);
    }

    /// <summary>She rolls toward the attack, one step before it would have hurt her, and it goes through her.</summary>
    [Theory]
    [InlineData('r')]
    [InlineData('b')]
    [InlineData('t')]
    public void ARollReallyAvoidsAnAttack(char kind)
    {
        AreaRun careless = StartBeside(kind);
        int stepsUntilHurt = careless.PlayUntil(() => careless.Has(FightEventKind.HeroHurt));

        for (int stepsBefore = 1; stepsBefore <= 6; stepsBefore++)
        {
            AreaRun careful = StartBeside(kind);
            careful.Play(stepsUntilHurt - 1 - stepsBefore);
            Vector2 toEnemy = careful.Enemies.All[0].Walker.Feet - careful.Hero.Feet;
            int dodged = 0;

            // Until this attack is over. The next one comes later.
            for (int step = 0; step < TestRules.Times.Count(Rules.Fight.Roll.Seconds); step++)
            {
                careful.Step(new HeroInput(toEnemy, IsRollPressed: step == 0));
                Assert.False(careful.Has(FightEventKind.EnemyAttacked));
                dodged += careful.Count(FightEventKind.AttackDodged);
                Assert.False(careful.Has(FightEventKind.HeroHurt), $"The {kind} hurt her although she rolled {stepsBefore} steps before.");
            }

            Assert.Equal(1, dodged);
            Assert.Equal(Rules.Fight.MostHits, careful.Hero.HitsLeft);
        }
    }

    /// <summary>An attack that touched her while nothing could hurt her is over for her, also when it is still there afterward.</summary>
    [Fact]
    public void AnAttackThatWasDodgedCannotHurtAfterTheRoll()
    {
        RunRules rules = Rules
            .ChangeFight(fight => fight with { Roll = fight.Roll with { Tiles = 0f, SecondsSafe = 0.1f } })
            .ChangeEnemies(enemies => enemies with { Rat = enemies.Rat with { TilesOfLeap = 2.4f, SecondsOfLeap = 1f } });
        AreaRun careless = Arena.Start(rules, "..........", "..S..r....", "..........");
        int stepsUntilHurt = careless.PlayUntil(() => careless.Has(FightEventKind.HeroHurt));
        AreaRun careful = Arena.Start(rules, "..........", "..S..r....", "..........");
        careful.Play(stepsUntilHurt - 2);
        careful.Step(new HeroInput(Vector2.Zero, IsRollPressed: true));
        int stepsInHer = 0;

        while (careful.Enemies.All[0].State == EnemyState.Attacking)
        {
            careful.Step(default);
            stepsInHer += careful.Hero.CanBeHurt && careful.Enemies.All[0].Box.Overlaps(careful.Hero.Box) ? 1 : 0;
        }

        Assert.True(stepsInHer > 10);
        Assert.Equal(rules.Fight.MostHits, careful.Hero.HitsLeft);
    }

    /// <summary>Without any safe time after a hit, one attack would hurt her in every step in which it touches her.</summary>
    [Theory]
    [InlineData('r')]
    [InlineData('b')]
    [InlineData('t')]
    public void NoAttackLandsTwice(char kind)
    {
        RunRules rules = Rules
            .ChangeFight(fight => fight with
            {
                MostHits = 100,
                Hurt = new HurtRules { SecondsSafe = 0f, SecondsWithoutControl = 0f },
            })
            .ChangeEveryEnemy(common => common with
            {
                Attack = common.Attack with { KnockBack = new KnockBackRules { Tiles = 0f, Seconds = 0.1f } },
            });
        AreaRun run = StartBeside(kind, rules);
        int attacks = 0;
        int hits = 0;

        run.Play(1200, afterStep: () =>
        {
            attacks += run.Count(FightEventKind.EnemyAttacked);
            hits += run.Count(FightEventKind.HeroHurt);
            Assert.InRange(hits, 0, attacks);
        });

        Assert.True(hits >= 5, $"Only {hits} of {attacks} attacks hit.");
        Assert.Equal(100 - hits, run.Hero.HitsLeft);
    }

    /// <summary>The blade hits for a whole second here, and still takes only one hit from each enemy that it touches.</summary>
    [Theory]
    [InlineData('r')]
    [InlineData('b')]
    [InlineData('t')]
    public void NoSwingLandsTwice(char kind)
    {
        RunRules rules = WithLongShovel(Harmless(Rules))
            .ChangeFight(fight => fight with { Swing = fight.Swing with { SecondsOfHit = 1f } })
            .ChangeEveryEnemy(common => common with { MostHits = 3 });
        AreaRun run = Arena.Start(rules, "..........", $"..S.{kind}{kind}....", "..........");
        Enemy[] enemies = [.. run.Enemies.All];

        for (int swing = 1; swing <= 3; swing++)
        {
            int hits = 0;
            run.Step(new HeroInput(Vector2.Zero, IsSwingPressed: true));
            run.Play(75, afterStep: () => hits += run.Count(FightEventKind.EnemyHit) + run.Count(FightEventKind.EnemyBeaten));

            Assert.Equal(swing, run.Hero.SwingNumber);
            Assert.Equal(2, hits);
            Assert.All(enemies, enemy => Assert.Equal(3 - swing, enemy.HitsLeft));
        }

        run.Play(60);
        Assert.Empty(run.Enemies.All);
    }

    [Fact]
    public void AHitStopsTheWarningOfARatButNotOfABoar()
    {
        Assert.Equal((EnemyState.Dazed, false), HitWhileItWarns('r'));
        Assert.Equal((EnemyState.Warning, true), HitWhileItWarns('b'));

        static (EnemyState State, bool Attacks) HitWhileItWarns(char kind)
        {
            AreaRun run = StartBeside(kind, WithLongShovel(Rules));
            Enemy enemy = Assert.Single(run.Enemies.All);
            run.PlayUntil(() => run.Has(FightEventKind.EnemyWarned));
            run.Step(new HeroInput(Vector2.Zero, IsSwingPressed: true));
            run.PlayUntil(() => run.Has(FightEventKind.EnemyHit), mostSteps: 10);
            EnemyState state = enemy.State;
            int stepsUntilAttack = TestRules.Times.Count(GetRules(enemy.Kind).Attack.SecondsOfWarning);
            bool attacks = false;
            run.Play(stepsUntilAttack, afterStep: () => attacks |= run.Has(FightEventKind.EnemyAttacked));
            return (state, attacks);
        }
    }

    [Fact]
    public void ABlowPushesAnEnemyAwayFromHerAsFarAsItsNumberSays()
    {
        AreaRun run = Arena.Start(WithLongShovel(Harmless(Rules)), "............", "..S.r.......", "............");
        Enemy rat = Assert.Single(run.Enemies.All);
        run.Step(new HeroInput(Right, IsSwingPressed: true));
        run.PlayUntil(() => run.Has(FightEventKind.EnemyHit), mostSteps: 10);
        Vector2 start = rat.Walker.PreviousFeet;
        Vector2 away = Vector2.Normalize(rat.Walker.Feet - start);
        EnemyHurtRules hurt = Rules.Enemies.Rat.Common.Hurt;

        int steps = run.PlayUntil(() => rat.State != EnemyState.Dazed);

        // It was already dazed in the step of the blow.
        Assert.Equal(TestRules.Times.Count(hurt.SecondsDazed), steps + 1);
        Assert.InRange(Vector2.Distance(start + (away * hurt.KnockBack.Tiles), rat.Walker.Feet), 0f, 0.05f);
    }

    [Fact]
    public void ABoarThatRunsIntoAWallIsDazed()
    {
        AreaRun run = Arena.Start(Rules, "..........", ".b...S...#", "..........");
        Enemy boar = Assert.Single(run.Enemies.All);
        run.PlayUntil(() => run.Has(FightEventKind.EnemyWarned));

        // In the last part of the warning it does not aim anymore.
        run.Play(TestRules.Times.Count(Rules.Enemies.Boar.Common.Attack.SecondsOfWarning) - 5);
        run.PlayUntil(() => run.Has(FightEventKind.EnemyRanIntoWall), new HeroInput(Up));

        Assert.Equal(Rules.Fight.MostHits, run.Hero.HitsLeft);
        Assert.InRange(boar.Walker.Feet.X, 8f, 9f);
        Assert.Equal(EnemyState.Dazed, boar.State);
        Assert.Equal(TestRules.Times.Count(Rules.Enemies.Boar.SecondsDazedByWall), run.PlayUntil(() => boar.State != EnemyState.Dazed));
    }

    /// <summary>The boar no longer aims shortly before it runs, so one step aside is enough.</summary>
    [Fact]
    public void SheCanStepAsideFromABoar()
    {
        AreaRun run = Arena.Start(Rules, [.. Enumerable.Repeat("..........", 4), ".b...S....", .. Enumerable.Repeat("..........", 4)]);
        run.PlayUntil(() => run.Has(FightEventKind.EnemyWarned));
        AttackRules attack = Rules.Enemies.Boar.Common.Attack;
        run.Play(TestRules.Times.Count(attack.SecondsOfWarning - attack.SecondsWithoutAiming));

        run.Play(60, new HeroInput(Up), afterStep: () => Assert.False(run.Has(FightEventKind.HeroHurt)));
    }

    [Fact]
    public void AToadStaysAwayFromHerAndARatComesClose()
    {
        float toad = PlayAndMeasureDistance('t');
        float rat = PlayAndMeasureDistance('r');

        Assert.True(toad > 3f, $"The toad was {toad} tiles away.");
        Assert.True(rat < 2.5f, $"The rat was {rat} tiles away.");

        static float PlayAndMeasureDistance(char kind)
        {
            string[] rows = [.. Enumerable.Repeat(new string('.', 24), 15)];
            rows[7] = $"...S..{kind}.................";
            AreaRun run = Arena.Start(Harmless(Rules), rows);
            run.Play(400);
            return Vector2.Distance(run.Enemies.All[0].Walker.Feet, run.Hero.Feet);
        }
    }

    [Theory]
    [InlineData("S..~~..t", true)]
    [InlineData("S..#...t", false)]
    public void AToadSpitsOverWaterButNotOverWalls(string row, bool spits)
    {
        RunRules rules = Rules.ChangeEveryEnemy(common => common with { Attack = common.Attack with { StartsWithinTiles = 10f }, NoticesWithinTiles = 10f });
        AreaRun run = Arena.Start(rules, row);
        bool isHurt = false;

        run.Play(300, afterStep: () => isHurt |= run.Has(FightEventKind.HeroHurt));

        Assert.Equal(spits, isHurt);
    }

    [Fact]
    public void AWallStopsSpitAndTheShovelSweepsItAway()
    {
        AreaRun hiding = Arena.Start(Rules, "........", "S...t...", "#.......");
        hiding.PlayUntil(() => hiding.Spits.All.Count > 0);
        hiding.Play(1, new HeroInput(Up, IsRollPressed: true));
        hiding.PlayUntil(() => hiding.Has(FightEventKind.SpitBurst), mostSteps: 120);
        Assert.Empty(hiding.Spits.All);

        AreaRun fighting = StartBeside('t');
        fighting.PlayUntil(() => fighting.Spits.All.Count > 0);
        int swept = 0;

        for (int step = 0; step < 90 && swept == 0; step++)
        {
            Vector2 toSpit = fighting.Spits.All[0].Place - fighting.Hero.Box.Middle;
            fighting.Step(new HeroInput(Vector2.Zero, IsSwingPressed: toSpit.Length() < 2f));
            swept = fighting.Count(FightEventKind.SpitSweptAway);
        }

        Assert.Equal((1, Rules.Fight.MostHits), (swept, fighting.Hero.HitsLeft));
    }

    [Fact]
    public void AnEnemyNoticesHerOnlyWithoutAWallBetweenAndNotFromFarAway()
    {
        Assert.True(Notices("S...r"));
        Assert.True(Notices("S.~.r"));
        Assert.False(Notices("S.#.r"));
        Assert.False(Notices("S.........................r"));

        static bool Notices(string row)
        {
            AreaRun run = Arena.Start(Rules, row);
            bool hasNoticed = false;
            run.Play(300, afterStep: () => hasNoticed |= run.Has(FightEventKind.EnemyNoticed));
            return hasNoticed;
        }
    }

    [Theory]
    [InlineData('r')]
    [InlineData('b')]
    [InlineData('t')]
    public void AnEnemyFollowsHerAroundAWall(char kind)
    {
        AreaRun run = Arena.Start(
            Harmless(Rules),
            ".............",
            "...#######...",
            "...#.....#...",
            $"...#..{kind}..#...",
            "...#.....#...",
            "...###.###...",
            ".............",
            "......S......",
            ".............");
        run.PlayUntil(() => run.Has(FightEventKind.EnemyNoticed));

        // She runs around the house to the other side, where nobody inside can see her.
        run.PlayUntil(() => run.Hero.Feet.X > 11f, new HeroInput(Right));
        run.PlayUntil(() => run.Hero.Feet.Y > 8f, new HeroInput(Up));
        run.PlayUntil(() => run.Hero.Feet.X < 6.5f, new HeroInput(-Right));

        Enemy enemy = Assert.Single(run.Enemies.All);
        run.PlayUntil(() => run.Area.IsSightFree(enemy.Box.Middle, run.Hero.Box.Middle), mostSteps: 1200);
        Assert.NotEqual(EnemyState.AtHome, enemy.State);
    }

    [Fact]
    public void AnEnemyGivesUpWhenSheIsFarAwayAndGoesHome()
    {
        AreaRun run = Arena.Start(Harmless(Rules), $"{new string('.', 60)}S..r....");
        Enemy rat = Assert.Single(run.Enemies.All);
        Vector2 home = rat.Walker.Feet;
        run.PlayUntil(() => run.Has(FightEventKind.EnemyNoticed));

        run.PlayUntil(() => run.Has(FightEventKind.EnemyGaveUp), new HeroInput(-Right));
        float farthest = Vector2.Distance(home, rat.Walker.Feet);
        run.PlayUntil(() => rat.State == EnemyState.AtHome);

        Assert.True(farthest > 3f);
        Assert.InRange(Vector2.Distance(home, rat.Walker.Feet), 0f, 0.1f);
    }

    [Fact]
    public void WhenSheIsBeatenTheyLeaveHerAlone()
    {
        AreaRun run = Arena.Start(Rules.ChangeFight(fight => fight with { MostHits = 1, SecondsBeaten = 10f }), "......", "S.rrb.", "......");
        run.PlayUntil(() => run.Has(FightEventKind.HeroBeaten));

        // Whoever is in the middle of an attack finishes it.
        run.Play(120);
        run.Play(300, afterStep: () => Assert.False(run.Has(FightEventKind.EnemyWarned) || run.Has(FightEventKind.EnemyAttacked)));

        Assert.All(run.Enemies.All, enemy => Assert.Contains(enemy.State, new[] { EnemyState.AtHome, EnemyState.GoingHome }));
    }

    /// <summary>A group is fair only when not everybody jumps at once.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void OnlyAFewAttackAtTheSameTime(int most)
    {
        RunRules rules = Rules
            .ChangeEnemies(enemies => enemies with { MostAttackersAtOnce = most })
            .ChangeFight(fight => fight with { MostHits = 100 });
        AreaRun run = Arena.Start(rules, ".........", ".r.b.r.t.", "....S....", ".r.r.r.r.", ".........");
        int mostSeen = 0;

        run.Play(1200, afterStep: () =>
        {
            int attackers = run.Enemies.All.Count(enemy => enemy.IsAttackingSoonOrNow);
            mostSeen = Math.Max(mostSeen, attackers);
        });

        Assert.Equal(most, mostSeen);
    }

    [Fact]
    public void EnemiesMakeRoomForEachOther()
    {
        AreaRun run = Arena.Start(Harmless(Rules), "............", "............", "S....rrrr...", "............", "............");
        run.Play(600);

        // They may touch for a moment while they walk, but nobody stands in somebody else.
        int stepsInEachOther = 0;
        run.Play(300, afterStep: () =>
        {
            Enemy[] rats = [.. run.Enemies.All];
            stepsInEachOther += rats.Any(rat => rats.Any(other => other != rat && other.Box.Grow(-0.1f).Overlaps(rat.Box))) ? 1 : 0;
        });

        Assert.InRange(stepsInEachOther, 0, 30);
    }

    [Fact]
    public void ABlowMakesEverythingStandStillForAMoment()
    {
        RunRules rules = WithLongShovel(Harmless(Rules)).ChangeFight(fight => fight with { SecondsOfImpact = 0.1f });
        AreaRun run = Arena.Start(rules, "S.r.");
        run.Step(new HeroInput(Right, IsSwingPressed: true));
        run.PlayUntil(() => run.Has(FightEventKind.EnemyHit), mostSteps: 10);
        Vector2 heroFeet = run.Hero.Feet;
        Vector2 ratFeet = run.Enemies.All[0].Walker.Feet;

        for (int step = 0; step < TestRules.Times.Count(0.1f); step++)
        {
            // A press in this time is not lost.
            run.Step(new HeroInput(Right, IsRollPressed: step == 0));
            Assert.True(run.StoodStill);
            Assert.Equal((heroFeet, ratFeet), (run.Hero.Feet, run.Enemies.All[0].Walker.Feet));
        }

        run.Step(default);
        Assert.False(run.StoodStill);
        Assert.Equal(HeroAction.Roll, run.Hero.Action);
        Assert.NotEqual(ratFeet, run.Enemies.All[0].Walker.Feet);
    }

    /// <summary>Starts with an enemy a little to the right of her, on a field without walls nearby.</summary>
    private static AreaRun StartBeside(char kind, RunRules? rules = null)
    {
        string empty = new('.', 24);
        return Arena.Start(rules ?? Rules, [.. Enumerable.Repeat(empty, 9), $"..........S...{kind}.........", .. Enumerable.Repeat(empty, 9)]);
    }

    private static CommonEnemyRules GetRules(EnemyKind kind)
    {
        return Rules.Enemies.GetCommon(kind);
    }

    /// <summary>Makes a shovel that hits everybody around her, so that a test does not have to bring her close first.</summary>
    private static RunRules WithLongShovel(RunRules rules)
    {
        return rules.ChangeFight(fight => fight with { Swing = fight.Swing with { TilesOfReach = 10f, TilesBehind = 10f } });
    }

    /// <summary>Makes enemies that never want to attack.</summary>
    private static RunRules Harmless(RunRules rules)
    {
        SecondsRange veryLong = new() { Least = 100f, Most = 100f };
        return rules.ChangeEveryEnemy(common => common with { Attack = common.Attack with { SecondsUntilNext = veryLong } });
    }
}
