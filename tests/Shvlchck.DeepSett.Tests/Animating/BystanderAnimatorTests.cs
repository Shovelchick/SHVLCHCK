using System.Numerics;
using Shvlchck.Games.DeepSett.Animating;

namespace Shvlchck.DeepSett.Tests.Animating;

/// <summary>The villagers and the honeyguide.</summary>
public sealed class BystanderAnimatorTests
{
    private const int StepsPerSecond = 60;
    private static readonly Vector2 Home = new(10f, 10f);
    private static readonly Vector2 FarAway = new(30f, 10f);

    [Fact]
    public void AVillagerTurnsToTheHeroAndTalksWhileSheIsNear()
    {
        VillagerAnimator baker = new("baker", Home, TestFigures.Files.Villagers["baker"], TestFigures.Look.Villagers, StepsPerSecond);
        float near = TestFigures.Look.Villagers.TalksWithinTiles - 0.1f;

        Assert.Equal("stand-down", Show(FarAway));
        Assert.Equal("talk-right", Show(Home + new Vector2(near, 0f)));
        Assert.Equal("talk-up", Show(Home + new Vector2(0f, near)));

        // Afterward the villager still looks where she was last.
        Assert.Equal("stand-up", Show(FarAway));

        string Show(Vector2 hero)
        {
            baker.Step(hero);
            return baker.Player.Animation.Name;
        }
    }

    [Fact]
    public void TheHoneyguideFliesUpAndLandsAgainWithoutAJump()
    {
        HoneyguideAnimator bird = new(Home, TestFigures.Files.Honeyguide!, TestFigures.Look.Honeyguide, StepsPerSecond);
        Play(FarAway, seconds: 1);
        Assert.Equal((false, new BirdPlace(Home, 0f), "perch-down"), (bird.IsFlying, bird.Place, bird.Player.Animation.Name));

        Play(Home, seconds: 5);
        Assert.Equal((true, TestFigures.Look.Honeyguide.TilesUp), (bird.IsFlying, bird.Place.Height));
        Assert.StartsWith("fly-", bird.Player.Animation.Name, StringComparison.Ordinal);

        Play(FarAway, seconds: 5);
        Assert.Equal((false, new BirdPlace(Home, 0f)), (bird.IsFlying, bird.Place));
        Assert.StartsWith("perch-", bird.Player.Animation.Name, StringComparison.Ordinal);

        void Play(Vector2 hero, int seconds)
        {
            const float MostTilesInOneStep = 0.15f;

            for (int step = 0; step < seconds * StepsPerSecond; step++)
            {
                bird.Step(hero);
                Assert.True(Vector2.Distance(bird.PreviousPlace.Ground, bird.Place.Ground) < MostTilesInOneStep);
                Assert.True(MathF.Abs(bird.PreviousPlace.Height - bird.Place.Height) < MostTilesInOneStep);
            }
        }
    }
}
