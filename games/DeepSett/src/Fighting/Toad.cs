using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>A toad keeps away, swells up and spits, also over water.</summary>
internal sealed class Toad(
    int number, (int Column, int Row) tile, ToadRules rules, WayFinder wayToHero, EnemySurroundings surroundings)
    : Enemy(EnemyKind.Toad, number, tile, rules.Common, wayToHero, surroundings)
{
    protected override bool HurtsWithBody => false;

    protected override bool CanAttackReach()
    {
        return Surroundings.Area.IsSightFree(Box.Middle, Surroundings.Hero.Box.Middle);
    }

    protected override void BeginAttack()
    {
        Surroundings.Spits.Add(Number, Box.Middle, Aim);
        Walker.Glide(System.Numerics.Vector2.Zero);
    }

    protected override void StepAttack()
    {
        Rest();
    }
}
