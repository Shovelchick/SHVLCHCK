using System.Numerics;
using Shvlchck.Core;
using Shvlchck.DeepSett.Tests.Fighting;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.DeepSett.Tests.Animating;

/// <summary>The pictures of a fight follow its rules, whatever times the data files give them.</summary>
public sealed class HeroActionPicturesTests
{
    private static readonly HeroInput Swing = new(Vector2.Zero, IsSwingPressed: true);
    private static readonly HeroInput Roll = new(new Vector2(1f, 0f), IsRollPressed: true);
    private static readonly KnockBackRules Blow = new() { Tiles = 1f, Seconds = 0.2f };

    private static readonly Lazy<(HeroFile Rules, HeroAnimations Animations)> Files = new(ReadFiles);

    /// <summary>What the player sees and what hits must be the same thing.</summary>
    [Theory]
    [InlineData(0.05f, 0.17f, 0.1f)]
    [InlineData(0f, 0.05f, 0f)]
    [InlineData(0.3f, 0.6f, 0.4f)]
    public void TheStreakOfTheBladeShowsExactlyWhileItHits(float before, float hitting, float after)
    {
        RunRules rules = TestRules.WithoutImpact.ChangeFight(fight => fight with
        {
            Swing = fight.Swing with { SecondsBeforeHit = before, SecondsOfHit = hitting, SecondsAfterHit = after },
        });
        AreaRun run = Arena.Start(rules, Arena.DrawField(9));
        HeroAnimator animator = CreateAnimator(run);
        int stepsWithStreak = 0;

        run.Step(Swing);
        Check();
        run.Play(120, afterStep: Check);

        Assert.Equal(TestRules.Times.CountAtLeastOne(hitting), stepsWithStreak);
        Assert.Equal("stand-down", animator.Player.Animation.Name);

        void Check()
        {
            animator.Step(run.Hero.Walker, run.Hero.Moment);
            bool showsStreak = animator.Shown.Motion == HeroMotion.Swing
                && animator.Player.Frame >= FindFrame(animator, HeroMotion.SwingMoment)
                && animator.Player.Frame < FindFrame(animator, HeroMotion.SwingOverMoment);
            Assert.Equal(run.Hero.IsBladeHitting, showsStreak);
            stepsWithStreak += showsStreak ? 1 : 0;
        }
    }

    [Theory]
    [InlineData(0.2f)]
    [InlineData(0.38f)]
    [InlineData(1f)]
    public void SheIsOnHerFeetAgainWhenTheRollIsOver(float seconds)
    {
        RunRules rules = TestRules.WithoutImpact.ChangeFight(fight => fight with { Roll = fight.Roll with { Seconds = seconds } });
        AreaRun run = Arena.Start(rules, Arena.DrawField(15));
        HeroAnimator animator = CreateAnimator(run);
        run.Step(Roll);
        List<int> frames = [];

        while (run.Hero.Action == HeroAction.Roll)
        {
            animator.Step(run.Hero.Walker, run.Hero.Moment);
            Assert.Equal("roll-right", animator.Player.Animation.Name);
            frames.Add(animator.Player.Frame);
            run.Step(default);
        }

        Assert.Equal(frames.Order(), frames);
        Assert.Equal(0, frames[0]);
        Assert.InRange(frames[^1], FindFrame(animator, HeroMotion.FootDownMoment) / 2, FindFrame(animator, HeroMotion.FootDownMoment));
    }

    /// <summary>The last pictures of an action are only for somebody who stands still.</summary>
    [Fact]
    public void AfterAnActionSheRunsOnAtOnce()
    {
        AreaRun run = Arena.Start(TestRules.WithoutImpact, Arena.DrawField(15));
        HeroAnimator animator = CreateAnimator(run);
        HeroInput right = new(new Vector2(1f, 0f));
        run.Step(right with { IsSwingPressed = true });

        while (run.Hero.Action == HeroAction.Swing)
        {
            animator.Step(run.Hero.Walker, run.Hero.Moment);
            Assert.Equal("swing-right", animator.Player.Animation.Name);
            run.Step(right);
        }

        animator.Step(run.Hero.Walker, run.Hero.Moment);
        Assert.Contains(animator.Shown.Motion, new[] { "run", "start", "walk", "start-walking" });
    }

    [Fact]
    public void ASecondSwingBeginsWithItsFirstPicture()
    {
        AreaRun run = Arena.Start(TestRules.WithoutImpact, Arena.DrawField(9));
        HeroAnimator animator = CreateAnimator(run);
        List<int> firstFrames = [];

        for (int step = 0; step < 90; step++)
        {
            int swings = run.Hero.SwingNumber;
            run.Step(Swing);
            animator.Step(run.Hero.Walker, run.Hero.Moment);

            if (run.Hero.SwingNumber > swings)
            {
                firstFrames.Add(animator.Player.Frame);
            }
        }

        Assert.True(firstFrames.Count > 3);
        Assert.All(firstFrames, frame => Assert.Equal(0, frame));
    }

    [Fact]
    public void SheLooksHurtAndStaysOnTheGroundWhenSheIsBeaten()
    {
        AreaRun run = Arena.Start(TestRules.WithoutImpact.ChangeFight(fight => fight with { MostHits = 2 }), Arena.DrawField(9));
        HeroAnimator animator = CreateAnimator(run);
        run.Step(default);
        run.Hero.TakeAttack(new Vector2(1f, 0f), Blow);
        animator.Step(run.Hero.Walker, run.Hero.Moment);
        Assert.Equal(HeroMotion.Hurt, animator.Shown.Motion);

        run.PlayUntil(() => run.Hero.CanBeHurt);
        run.Hero.TakeAttack(new Vector2(1f, 0f), Blow);

        for (int step = 0; step < 100; step++)
        {
            animator.Step(run.Hero.Walker, run.Hero.Moment);
            Assert.Equal(HeroMotion.Beaten, animator.Shown.Motion);
            run.Step(default);
        }

        Assert.Equal(animator.Player.Animation.FrameCount - 1, animator.Player.Frame);
    }

    /// <summary>Without its moments, the streak would show at a wrong time, and nobody would know why.</summary>
    [Fact]
    public void AMissingMomentIsFoundWhileLoading()
    {
        using TemporaryDataFolder folder = new();
        folder.Change(
            "animations/hero-actions.json",
            "\"swing-over\", \"frame\": 14 }],\n      \"cells\": [640,",
            "\"late\", \"frame\": 14 }],\n      \"cells\": [640,");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => GameFiles.Read(folder.Data, Arena.StepsPerSecond));

        Assert.Contains("The animation 'swing-down' has no moment 'swing-over'", mistake.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ShowingAFightMakesNoGarbage()
    {
        RunRules rules = TestRules.Usual.ChangeFight(fight => fight with { MostHits = 100 });
        AreaRun run = Arena.Start(rules, Arena.DrawField(15));
        HeroAnimator animator = CreateAnimator(run);
        PlayRound();
        long before = GC.GetAllocatedBytesForCurrentThread();

        PlayRound();

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);

        void PlayRound()
        {
            for (int step = 0; step < 240; step++)
            {
                run.Step(new HeroInput(new Vector2(step / 60 % 2 == 0 ? 1f : -1f, 0f), IsSwingPressed: step % 50 == 0, IsRollPressed: step % 70 == 0));

                if (step == 200)
                {
                    run.Hero.TakeAttack(new Vector2(0f, 1f), Blow);
                }

                animator.Step(run.Hero.Walker, run.Hero.Moment);
            }
        }
    }

    private static int FindFrame(HeroAnimator animator, string moment)
    {
        return animator.Player.Animation.FindFrame(moment)!.Value;
    }

    private static HeroAnimator CreateAnimator(AreaRun run)
    {
        return new HeroAnimator(Files.Value.Animations, Files.Value.Rules, run.Hero.Walker.Facing, Arena.StepsPerSecond);
    }

    private static (HeroFile Rules, HeroAnimations Animations) ReadFiles()
    {
        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        HeroFile rules = data.Read(HeroFile.FileName, HeroFile.Format);
        return (rules, HeroAnimations.Load(data, rules));
    }
}
