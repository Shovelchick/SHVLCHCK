using Shvlchck.DeepSett.Tests.Fighting;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.DeepSett.Tests.Animating;

/// <summary>The pictures of an enemy must say what it does, because the player reads them to know when to roll.</summary>
public sealed class EnemyAnimatorTests
{
    private static readonly Dictionary<EnemyState, string[]> MotionsOfStates = new()
    {
        [EnemyState.AtHome] = ["stand", "walk"],
        [EnemyState.GoingHome] = ["stand", "walk"],
        [EnemyState.Following] = ["stand", "walk"],
        [EnemyState.Warning] = ["warn"],
        [EnemyState.Attacking] = ["attack"],
        [EnemyState.Resting] = ["rest"],
        [EnemyState.Dazed] = ["dazed"],
        [EnemyState.Beaten] = ["beaten"],
    };

    [Theory]
    [InlineData("S...r.....")]
    [InlineData("S...b....#")]
    [InlineData("S....t....")]
    public void EveryStateHasItsOwnPictures(string row)
    {
        AreaRun run = Arena.Start(TestRules.WithoutImpact, "..........", row, "..........");
        AreaAnimator animator = Follow(run);
        HashSet<string> seen = [];

        run.Play(900, afterStep: () =>
        {
            animator.Step(run);

            foreach (Enemy enemy in run.Enemies.All)
            {
                string motion = animator.Get(enemy).Motion;
                seen.Add(motion);
                Assert.Contains(motion, MotionsOfStates[enemy.State]);
                Assert.StartsWith($"{motion}-", animator.Get(enemy).Player.Animation.Name, StringComparison.Ordinal);
            }
        });

        Assert.Superset(new HashSet<string> { "stand", "walk", "warn", "attack", "rest" }, seen);
    }

    /// <summary>The last picture of the warning comes right before the attack, whatever the numbers in enemies.json are.</summary>
    [Fact]
    public void TheWarningAndTheLeapFollowTheRules()
    {
        AreaRun run = Arena.Start(TestRules.WithoutImpact, "......", "S..r..", "......");
        AreaAnimator animator = Follow(run);
        Enemy rat = run.Enemies.All.Single();
        List<int> warning = [];
        List<int> leap = [];
        run.PlayUntil(() =>
        {
            animator.Step(run);
            (rat.State switch
            {
                EnemyState.Warning => warning,
                EnemyState.Attacking => leap,
                _ => [],
            }).Add(animator.Get(rat).Player.Frame);
            return rat.State == EnemyState.Resting;
        });

        Assert.All(new[] { warning, leap }, frames => Assert.Equal(frames.Order(), frames));
        Assert.Equal(0, warning[0]);
        Assert.Equal(TestFigures.Files.Enemies[EnemyKind.Rat].Sheet["warn-down"].FrameCount - 1, warning[^1]);
        Assert.Equal(0, leap[0]);
    }

    [Fact]
    public void ABeatenEnemyFallsOver()
    {
        AreaRun run = Arena.Start(TestRules.WithoutImpact, "......", "S..r..", "......");
        AreaAnimator animator = Follow(run);
        Enemy rat = run.Enemies.All.Single();
        int blow = 0;
        int lastFrame = 0;

        while (rat.HitsLeft > 0)
        {
            blow++;
            rat.TakeBlow(blow, new(1f, 0f), stepsUntilGone: 24);
        }

        run.PlayUntil(() =>
        {
            if (run.Enemies.All.Count > 0)
            {
                animator.Step(run);
                Assert.Equal("beaten", animator.Get(rat).Motion);
                lastFrame = animator.Get(rat).Player.Frame;
            }

            return rat.IsGone;
        });

        Assert.InRange(lastFrame, TestFigures.Files.Enemies[EnemyKind.Rat].Sheet["beaten-down"].FrameCount - 3, int.MaxValue);
    }

    /// <summary>Nobody may see where an enemy looks later than it does, so its picture turns quickly.</summary>
    [Fact]
    public void ItsPictureLooksWhereTheAttackGoesWhenItBegins()
    {
        AreaRun run = Arena.Start(TestRules.WithoutImpact, "S.........", "..........", "....b.....", "..........", "..........");
        AreaAnimator animator = Follow(run);
        Enemy boar = run.Enemies.All.Single();

        run.PlayUntil(() =>
        {
            animator.Step(run);
            return boar.State == EnemyState.Attacking;
        });

        Assert.EndsWith($"-{SeenSide.From(boar.Aim, new SeenSide(0)).Name}", animator.Get(boar).Player.Animation.Name, StringComparison.Ordinal);
    }

    private static AreaAnimator Follow(AreaRun run)
    {
        return new AreaAnimator(run, TestFigures.Files, TestFigures.Look, Arena.StepsPerSecond);
    }
}
