using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>Walks to and fro on its ground.</summary>
internal sealed class Beetle : Creature
{
    private readonly float distancePerStep;
    private readonly float halfWidth;

    /// <inheritdoc cref="Creature(CreatureKind, CreatureRules, CreatureKindRules, TileMap, Vector2, int)"/>
    public Beetle(CreatureRules rules, TileMap map, Vector2 feet, int stepsPerSecond)
        : base(CreatureKind.Beetle, rules, rules.Beetle, map, feet, stepsPerSecond)
    {
        distancePerStep = rules.Beetle.TilesPerSecond / stepsPerSecond;
        halfWidth = rules.Beetle.Size.TilesWide / 2f;
        Begin(CreatureAction.Walk);
    }

    protected override void Live()
    {
        // The hero can dig the earth away under it.
        if (!RiseOrFall(Box))
        {
            return;
        }

        if (Action == CreatureAction.Turn)
        {
            if (GoOnTurning())
            {
                Begin(CreatureAction.Walk);
            }
        }
        else if (!Box.HasGroundAhead(Direction, halfWidth) || !Box.MoveSideways(Direction * distancePerStep, staysOnGround: true))
        {
            Begin(CreatureAction.Turn);
        }
    }
}
