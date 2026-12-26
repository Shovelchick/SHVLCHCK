using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>A rat comes close, crouches and leaps.</summary>
internal sealed class Rat(
    int number, (int Column, int Row) tile, RatRules rules, WayFinder wayToHero, EnemySurroundings surroundings)
    : Enemy(EnemyKind.Rat, number, tile, rules.Common, wayToHero, surroundings)
{
    private Push leap;

    public override float? AttackProgress => (float)(StepOfAttack - 1) / leap.Steps;

    protected override bool HurtsWithBody => true;

    protected override bool CanAttackReach()
    {
        return IsStraightWayToHeroFree();
    }

    protected override void BeginAttack()
    {
        leap = Push.Over(Aim, rules.TilesOfLeap, Times.CountAtLeastOne(rules.SecondsOfLeap), endSpeedShare: 1f, Times.StepsPerSecond);
        StepAttack();
    }

    protected override void StepAttack()
    {
        if (StepOfAttack > leap.Steps)
        {
            Rest();
            return;
        }

        Walker.Glide(leap.GetVelocity(StepOfAttack));
    }
}
