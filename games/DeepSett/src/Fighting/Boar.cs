using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>A boar paws the ground and runs straight ahead. It cannot turn meanwhile, so it runs into walls.</summary>
internal sealed class Boar(
    int number, (int Column, int Row) tile, BoarRules rules, WayFinder wayToHero, EnemySurroundings surroundings)
    : Enemy(EnemyKind.Boar, number, tile, rules.Common, wayToHero, surroundings)
{
    /// <summary>It ran into a wall when it got less than this part of its way. Along a wall it runs on.</summary>
    private const float LeastShareOfWay = 0.5f;

    protected override bool HurtsWithBody => true;

    protected override bool CanAttackReach()
    {
        return IsStraightWayToHeroFree();
    }

    protected override void BeginAttack()
    {
        StepAttack();
    }

    protected override void StepAttack()
    {
        float tilesInOneStep = rules.TilesPerSecondOfCharge / Times.StepsPerSecond;

        if (StepOfAttack * tilesInOneStep > rules.TilesOfCharge)
        {
            Rest();
        }
        else if (Walker.Glide(Aim * rules.TilesPerSecondOfCharge) < tilesInOneStep * LeastShareOfWay)
        {
            DazeByWall(rules.SecondsDazedByWall);
        }
    }
}
