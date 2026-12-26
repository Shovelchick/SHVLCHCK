using System.Numerics;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>Which places the shovel hits.</summary>
public sealed class SwingAreaTests
{
    [Theory]
    [InlineData(1f, 0f, true)]
    [InlineData(1.6f, 0f, true)]
    [InlineData(1.8f, 0f, false)]
    [InlineData(0f, 1f, true)]
    [InlineData(0f, -1.6f, true)]
    [InlineData(-0.3f, 0.5f, true)]
    [InlineData(-0.5f, 0f, false)]
    [InlineData(-1f, 0f, false)]
    public void TheBladeHitsWhatIsInFrontOfHerAndBesideHer(float right, float up, bool isHit)
    {
        SwingArea area = new(new Vector2(5f, 5f), new Vector2(1f, 0f), Reach: 1.5f, Behind: 0.2f);
        GroundBox box = GroundBox.Around(new Vector2(5f + right, 5f + up), size: 0.4f);

        Assert.Equal(isHit, area.FindHit(box) is not null);
    }

    /// <summary>Compares the area with many single points of the box, which is slow and simple.</summary>
    [Fact]
    public void TheAreaIsTheSameAsLookingAtEveryPoint()
    {
        const int PointsAcross = 60;
        Random random = new(Seed: 3);
        Facing[] sides = Enum.GetValues<Facing>();
        int hits = 0;

        for (int round = 0; round < 3000; round++)
        {
            SwingArea area = new(
                new Vector2(random.NextSingle(), random.NextSingle()),
                sides[random.Next(sides.Length)].GetDirection(),
                Reach: 0.3f + (random.NextSingle() * 2f),
                Behind: random.NextSingle() * 0.5f);
            Vector2 corner = new((random.NextSingle() * 6f) - 3f, (random.NextSingle() * 6f) - 3f);
            GroundBox box = new(corner, corner + new Vector2(0.1f + random.NextSingle(), 0.1f + random.NextSingle()));

            // A point of the grid can miss a corner that is only just inside, so the two answers may differ at the very edge.
            bool isPointInside = HasPointInside(area, box, PointsAcross);
            bool isPointInsideLarger = HasPointInside(area with { Reach = area.Reach + 0.03f, Behind = area.Behind + 0.03f }, box, PointsAcross);
            bool isHit = area.FindHit(box) is not null;
            Assert.True(!isPointInside || isHit, $"{area} should hit {box}.");
            Assert.True(!isHit || isPointInsideLarger, $"{area} should not hit {box}.");
            hits += isHit ? 1 : 0;
        }

        Assert.InRange(hits, 300, 2700);
    }

    [Fact]
    public void AWallProtectsFromTheShovel()
    {
        RunRules rules = TestRules.WithoutImpact.ChangeFight(fight => fight with { Swing = fight.Swing with { TilesOfReach = 4f } });
        AreaRun open = Arena.Start(rules, ".....", ".S.r.", ".....");
        AreaRun walled = Arena.Start(rules, "..#..", ".S#r.", "..#..");
        AreaRun acrossWater = Arena.Start(rules, "..~..", ".S~r.", "..~..");

        Assert.True(HitsAtOnce(open));
        Assert.False(HitsAtOnce(walled));
        Assert.True(HitsAtOnce(acrossWater));

        static bool HitsAtOnce(AreaRun run)
        {
            Enemy rat = Assert.Single(run.Enemies.All);
            int hitsBefore = rat.HitsLeft;
            run.Step(new HeroInput(new Vector2(1f, 0f), IsSwingPressed: true));
            run.Play(15);
            return rat.HitsLeft < hitsBefore;
        }
    }

    [Theory]
    [InlineData("S....", true)]
    [InlineData("S.~~.", true)]
    [InlineData("S.#..", false)]
    [InlineData("S...#", false)]
    public void NobodySeesPastAWallButEverybodyPastWater(string row, bool isFree)
    {
        Area area = Arena.Draw(row);

        Assert.Equal(isFree, area.IsSightFree(new Vector2(0.5f), new Vector2(4.2f, 0.5f)));
        Assert.Equal(isFree, area.IsSightFree(new Vector2(4.2f, 0.5f), new Vector2(0.5f)));
    }

    private static bool HasPointInside(SwingArea area, GroundBox box, int pointsAcross)
    {
        for (int across = 0; across <= pointsAcross; across++)
        {
            for (int up = 0; up <= pointsAcross; up++)
            {
                Vector2 point = box.LowerLeft + (box.Size * new Vector2(across, up) / pointsAcross);
                Vector2 way = point - area.Middle;

                if (way.Length() < area.Reach && Vector2.Dot(way, area.Ahead) > -area.Behind)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
