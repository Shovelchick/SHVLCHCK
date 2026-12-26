using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>Flies to and fro around its place. Its way follows only from the time, and the level must leave room for it.</summary>
internal sealed class Bee : Creature
{
    private readonly BeeRules rules;
    private readonly Vector2 home;
    private readonly int stepsForRound;
    private readonly int stepsToTurn;
    private int stepInRound;

    /// <inheritdoc cref="Creature(CreatureKind, CreatureRules, CreatureKindRules, TileMap, Vector2, int)"/>
    public Bee(CreatureRules rules, TileMap map, Vector2 feet, int stepsPerSecond)
        : base(CreatureKind.Bee, rules, rules.Bee, map, feet, stepsPerSecond)
    {
        this.rules = rules.Bee;
        home = feet;
        stepsForRound = Math.Max(4, CountSteps(this.rules.SecondsForRound));
        stepsToTurn = CountSteps(this.rules.SecondsToTurn);
        Begin(CreatureAction.Fly);
    }

    /// <summary>Gives how far a bee is away from its place. It begins there and flies to the left first.</summary>
    /// <param name="rules">How it moves.</param>
    /// <param name="round">How much of the round is over, from 0 to 1.</param>
    public static Vector2 FindShift(BeeRules rules, float round)
    {
        float angle = MathF.Tau * round;
        return new Vector2(
            -MathF.Sin(angle) * rules.TilesToEachSide, MathF.Sin(angle * rules.WavesInRound) * rules.TilesUpAndDown);
    }

    protected override void Live()
    {
        stepInRound = (stepInRound + 1) % stepsForRound;
        Box.Place(home + FindShift(rules, (float)stepInRound / stepsForRound));

        if (Action == CreatureAction.Turn)
        {
            if (GoOnTurning())
            {
                Begin(CreatureAction.Fly);
            }
        }
        else if (IsNearTurn())
        {
            Begin(CreatureAction.Turn);
        }
    }

    /// <summary>The middle of turning around is where it changes its direction, a quarter and three quarters into the round.</summary>
    private bool IsNearTurn()
    {
        int start = (stepInRound + (stepsToTurn / 2)) % (stepsForRound / 2);
        return start == stepsForRound / 4;
    }
}
