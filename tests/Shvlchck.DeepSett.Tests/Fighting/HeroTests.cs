using System.Numerics;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>What the hero can do in a fight, without any enemy.</summary>
public sealed class HeroTests
{
    private static readonly RunRules Rules = TestRules.WithoutImpact;
    private static readonly HeroInput Swing = new(Vector2.Zero, IsSwingPressed: true);
    private static readonly HeroInput Roll = new(Vector2.Zero, IsRollPressed: true);
    private static readonly Vector2 Right = new(1f, 0f);
    private static readonly KnockBackRules Blow = new() { Tiles = 1.5f, Seconds = 0.2f };

    private readonly AreaRun run = Arena.Start(Rules, Arena.DrawField(21));

    private Hero Hero => run.Hero;

    [Fact]
    public void TheBladeHitsOnlyAfterTheWindUpAndOnlyForItsTime()
    {
        SwingRules swing = Rules.Fight.Swing;
        int before = TestRules.Times.Count(swing.SecondsBeforeHit);
        int hitting = TestRules.Times.Count(swing.SecondsOfHit);
        int after = TestRules.Times.Count(swing.SecondsAfterHit);
        List<bool> isHitting = [];
        List<HeroAction> actions = [];
        run.Step(Swing);
        Note();

        run.Play(before + hitting + after, afterStep: Note);

        Assert.Equal(
            [.. Enumerable.Repeat(false, before), .. Enumerable.Repeat(true, hitting), .. Enumerable.Repeat(false, after + 1)], isHitting);
        Assert.Equal(before + hitting + after, actions.Count(action => action == HeroAction.Swing));
        Assert.Equal(HeroAction.Walk, actions[^1]);

        void Note()
        {
            isHitting.Add(Hero.IsBladeHitting);
            actions.Add(Hero.Action);
        }
    }

    /// <summary>The player decides where the blow goes, also when she has just looked to another side.</summary>
    [Theory]
    [InlineData(1f, 0f, Facing.Right)]
    [InlineData(-1f, 0f, Facing.Left)]
    [InlineData(0f, 1f, Facing.Up)]
    [InlineData(0f, -1f, Facing.Down)]
    internal void ASwingGoesToWhereThePlayerSteers(float x, float y, Facing expected)
    {
        run.Play(20, new HeroInput(new Vector2(-x, -y)));

        run.Step(new HeroInput(new Vector2(x, y), IsSwingPressed: true));

        Assert.Equal((HeroAction.Swing, expected), (Hero.Action, Hero.Walker.Facing));
        Assert.Equal(expected.GetDirection(), Hero.SwingArea.Ahead);
    }

    [Fact]
    public void WhileSheSwingsSheIsSlowerAndKeepsLookingToTheSameSide()
    {
        run.Play(30, new HeroInput(Right));
        run.Step(new HeroInput(Right, IsSwingPressed: true));

        run.Play(12, new HeroInput(new Vector2(0f, 1f)));

        Assert.Equal((HeroAction.Swing, Facing.Right), (Hero.Action, Hero.Walker.Facing));
        Assert.Equal(Rules.Walk.TilesPerSecond * Rules.Fight.Swing.SpeedShare, Hero.Walker.Velocity.Length(), tolerance: 0.001f);
    }

    [Theory]
    [InlineData(1f, 0f)]
    [InlineData(0f, -1f)]
    [InlineData(0.7f, 0.7f)]
    [InlineData(-1f, 1f)]
    [InlineData(0.2f, 0.1f)]
    public void ARollIsAsLongAsItsNumbersSayInEveryDirection(float x, float y)
    {
        RollRules roll = Rules.Fight.Roll;
        Vector2 start = Hero.Feet;
        run.Step(new HeroInput(new Vector2(x, y), IsRollPressed: true));

        int steps = 1 + run.PlayUntil(() => Hero.Action != HeroAction.Roll);

        Assert.Equal(TestRules.Times.Count(roll.Seconds) + 1, steps);
        Vector2 way = Hero.Feet - start;

        // The step after the roll already stops her, and does not go farther than one step.
        float oneStep = Rules.Walk.TilesPerSecond / Arena.StepsPerSecond;
        Assert.InRange(way.Length(), roll.Tiles - 0.01f, roll.Tiles + (2f * oneStep));
        Assert.Equal(1f, Vector2.Dot(Vector2.Normalize(way), Vector2.Normalize(new Vector2(x, y))), tolerance: 0.001f);
    }

    [Fact]
    public void WithoutSteeringSheRollsToWhereSheLooks()
    {
        run.Play(5, new HeroInput(new Vector2(-1f, 0f)));
        run.Play(20);
        float start = Hero.Feet.X;

        run.Step(Roll);
        run.Play(30);

        Assert.True(Hero.Feet.X < start - 2f);
    }

    /// <summary>The roll is safe from its first step on, for exactly the time in the data file, and not longer.</summary>
    [Fact]
    public void NothingHurtsHerInTheSafePartOfARoll()
    {
        int safeSteps = TestRules.Times.Count(Rules.Fight.Roll.SecondsSafe);
        int allSteps = TestRules.Times.Count(Rules.Fight.Roll.Seconds);
        Assert.True(safeSteps < allSteps);

        for (int step = 1; step <= allSteps; step++)
        {
            AreaRun rolling = Arena.Start(Rules, Arena.DrawField(21));
            rolling.Step(Roll);
            rolling.Play(step - 1);

            AttackResult result = rolling.Hero.TakeAttack(Right, Blow);

            Assert.Equal(step <= safeSteps ? AttackResult.Dodged : AttackResult.Hurt, result);
            Assert.Equal(Rules.Fight.MostHits - (step <= safeSteps ? 0 : 1), rolling.Hero.HitsLeft);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    [InlineData(17)]
    public void ARollStopsASwingAtAnyMoment(int stepsAfterSwing)
    {
        run.Step(Swing);
        run.Play(stepsAfterSwing);
        Assert.Equal(HeroAction.Swing, Hero.Action);

        run.Step(Roll);

        Assert.Equal(HeroAction.Roll, Hero.Action);
        Assert.True(Hero.IsDodging);
        Assert.False(Hero.IsBladeHitting);
    }

    [Fact]
    public void ANewRollHasToWaitAMoment()
    {
        RollRules roll = Rules.Fight.Roll;
        List<HeroAction> actions = [];

        run.Play(120, Roll, afterStep: () => actions.Add(Hero.Action));

        int first = TestRules.Times.Count(roll.Seconds);
        int pause = actions.Skip(first).TakeWhile(action => action != HeroAction.Roll).Count();
        Assert.All(actions.Take(first), action => Assert.Equal(HeroAction.Roll, action));
        Assert.Equal(TestRules.Times.Count(roll.SecondsUntilNext), pause);
    }

    [Fact]
    public void APressThatComesALittleEarlyStillCounts()
    {
        int swingSteps = CountSwingSteps();
        int remembered = TestRules.Times.Count(Rules.Fight.SecondsRemembered);

        Assert.True(SwingsAgainAfterPressing(stepsBeforeEnd: remembered));
        Assert.False(SwingsAgainAfterPressing(stepsBeforeEnd: remembered + 1));

        bool SwingsAgainAfterPressing(int stepsBeforeEnd)
        {
            AreaRun swinging = Arena.Start(Rules, Arena.DrawField(21));
            swinging.Step(Swing);
            swinging.Play(swingSteps - stepsBeforeEnd - 1);
            swinging.Step(Swing);
            Assert.Equal(1, swinging.Hero.SwingNumber);
            swinging.Play(30);
            return swinging.Hero.SwingNumber == 2;
        }
    }

    [Fact]
    public void AHitTakesOneAwayPushesHerAndKeepsTheRestAwayForAMoment()
    {
        Vector2 start = Hero.Feet;
        run.Step(default);

        Assert.Equal(AttackResult.Hurt, Hero.TakeAttack(Right, Blow));
        Assert.Equal((HeroAction.Hurt, Rules.Fight.MostHits - 1), (Hero.Action, Hero.HitsLeft));
        Assert.Equal(AttackResult.Nothing, Hero.TakeAttack(Right, Blow));

        int stepsWithoutControl = run.PlayUntil(() => Hero.Action == HeroAction.Walk, new HeroInput(new Vector2(0f, 1f)));
        Assert.Equal(TestRules.Times.Count(Rules.Fight.Hurt.SecondsWithoutControl) + 1, stepsWithoutControl);
        Assert.Equal(start.X + Blow.Tiles, Hero.Feet.X, tolerance: 0.02f);
        Assert.Equal(Facing.Up, Hero.Walker.Facing);

        int stepsUntilHurt = stepsWithoutControl + run.PlayUntil(() => Hero.CanBeHurt);
        Assert.Equal(TestRules.Times.Count(Rules.Fight.Hurt.SecondsSafe), stepsUntilHurt);
        Assert.Equal(AttackResult.Hurt, Hero.TakeAttack(Right, Blow));
        Assert.Equal(Rules.Fight.MostHits - 2, Hero.HitsLeft);
    }

    /// <summary>However strong a blow is and wherever she stands, a wall holds her.</summary>
    [Fact]
    public void NoKnockBackOrRollPutsHerIntoAWall()
    {
        Random random = new(Seed: 37);
        BoxSize box = Rules.Walk.Box;

        for (int round = 0; round < 400; round++)
        {
            AreaRun pushed = Arena.Start(Rules, RandomArena.Draw(random, wallShare: 0.3f));

            for (int way = 0; way < 6; way++)
            {
                (float sin, float cos) = MathF.SinCos(random.NextSingle() * MathF.Tau);
                KnockBackRules blow = new() { Tiles = random.NextSingle() * 12f, Seconds = 0.05f + (random.NextSingle() * 0.3f) };

                if (random.Next(2) == 0)
                {
                    pushed.Hero.TakeAttack(new Vector2(cos, sin), blow);
                }

                HeroInput input = new(new Vector2(sin, cos), IsRollPressed: random.Next(2) == 0);
                pushed.Play(random.Next(1, 90), input, afterStep: () =>
                    Assert.False(
                        GroundCheck.IsInsideGround(pushed.Area.Map, box.TilesWide, box.TilesHigh, pushed.Hero.Feet),
                        $"She is in a wall at {pushed.Hero.Feet}."));
            }
        }
    }

    [Fact]
    public void AfterTheLastHitSheLiesThereAndThenTheAreaStartsAgain()
    {
        AreaRun losing = Arena.Start(Rules, "S.........r");
        losing.Play(30, new HeroInput(Right));
        int hits = 0;

        while (losing.Hero.Action != HeroAction.Beaten)
        {
            losing.Step(default);
            hits += losing.Hero.TakeAttack(Right, Blow) == AttackResult.Hurt ? 1 : 0;
        }

        Assert.Equal((Rules.Fight.MostHits, 0), (hits, losing.Hero.HitsLeft));
        Assert.Equal(AttackResult.Nothing, losing.Hero.TakeAttack(Right, Blow));

        // Whatever the player presses, she cannot get up.
        HeroInput everything = new(Right, IsSwingPressed: true, IsRollPressed: true);
        int steps = losing.PlayUntil(() => losing.HasStartedAgain, everything);
        Assert.Equal(TestRules.Times.Count(Rules.Fight.SecondsBeaten) + 2, steps);

        Assert.Equal((1, Rules.Fight.MostHits, losing.Area.Start), (losing.BeatenCount, losing.Hero.HitsLeft, losing.Hero.Feet));
        Assert.Equal((HeroAction.Walk, true), (losing.Hero.Action, losing.Hero.CanBeHurt));
        Assert.Equal(EnemyState.AtHome, Assert.Single(losing.Enemies.All).State);
        Assert.True(losing.Has(FightEventKind.StartedAgain));

        losing.Step(default);
        Assert.False(losing.HasStartedAgain);
    }

    private static int CountSwingSteps()
    {
        SwingRules swing = Rules.Fight.Swing;
        return TestRules.Times.Count(swing.SecondsBeforeHit) + TestRules.Times.Count(swing.SecondsOfHit) + TestRules.Times.Count(swing.SecondsAfterHit);
    }
}
