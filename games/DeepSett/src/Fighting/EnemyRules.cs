using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>How the enemies behave. Distances are in tiles, and times in seconds.</summary>
internal sealed record EnemyRules
{
    [DataValue(
        "How many of them may warn or attack at the same time. The others wait for their turn, so that a group stays fair.",
        Minimum = 1,
        Maximum = 100)]
    public required int MostAttackersAtOnce { get; init; }

    [DataValue("How fast they make room for each other and for the hero, in tiles per second. With 0 they can stand in each other.", Minimum = 0, Maximum = 20)]
    public required float TilesPerSecondToMakeRoom { get; init; }

    [DataValue("How long somebody who is beaten is still there.", Minimum = 0, Maximum = 10)]
    public required float SecondsUntilGone { get; init; }

    [DataValue("The rat. It comes close, crouches and leaps at her.")]
    public required RatRules Rat { get; init; }

    [DataValue("The boar. It runs straight ahead from far away. Hits do not stop it, but walls do.")]
    public required BoarRules Boar { get; init; }

    [DataValue("The toad. It keeps away from her and spits.")]
    public required ToadRules Toad { get; init; }

    /// <summary>Gives what all kinds have.</summary>
    public CommonEnemyRules GetCommon(EnemyKind kind)
    {
        return kind switch
        {
            EnemyKind.Rat => Rat.Common,
            EnemyKind.Boar => Boar.Common,
            _ => Toad.Common,
        };
    }
}

/// <summary>The rat.</summary>
internal sealed record RatRules
{
    [DataValue("What it shares with the other kinds.")]
    public required CommonEnemyRules Common { get; init; }

    [DataValue("How far it leaps when nothing is in the way.", Minimum = 0.1, Maximum = 20)]
    public required float TilesOfLeap { get; init; }

    [DataValue("How long a leap takes.", Minimum = 0.05, Maximum = 5)]
    public required float SecondsOfLeap { get; init; }
}

/// <summary>The boar.</summary>
internal sealed record BoarRules
{
    [DataValue("What it shares with the other kinds.")]
    public required CommonEnemyRules Common { get; init; }

    [DataValue("How far it runs when nothing is in the way.", Minimum = 0.1, Maximum = 100)]
    public required float TilesOfCharge { get; init; }

    [DataValue("How fast it runs.", Minimum = 0.1, Maximum = 100)]
    public required float TilesPerSecondOfCharge { get; init; }

    [DataValue("How long it is dazed after it ran into a wall. That is the best moment to hit it.", Minimum = 0, Maximum = 20)]
    public required float SecondsDazedByWall { get; init; }
}

/// <summary>The toad.</summary>
internal sealed record ToadRules
{
    [DataValue("What it shares with the other kinds.")]
    public required CommonEnemyRules Common { get; init; }

    [DataValue("How fast its spit flies.", Minimum = 0.1, Maximum = 100)]
    public required float TilesPerSecondOfSpit { get; init; }

    [DataValue("How far its spit flies when nothing is in the way.", Minimum = 0.1, Maximum = 100)]
    public required float TilesOfSpit { get; init; }

    [DataValue("How wide and high the box of its spit is.", Minimum = 0.05, Maximum = 5)]
    public required float SpitSize { get; init; }
}

/// <summary>What all kinds of enemy have.</summary>
internal sealed record CommonEnemyRules
{
    [DataValue("How it walks. 'slowShare' is for strolling around while it has not noticed her.")]
    public required WalkFeel Walk { get; init; }

    [DataValue("How many blows beat it.", Minimum = 1, Maximum = 100)]
    public required int MostHits { get; init; }

    [DataValue("From how far away it notices her, when no wall is between them.", Minimum = 0, Maximum = 100)]
    public required float NoticesWithinTiles { get; init; }

    [DataValue("How far away she must be before it gives up and goes home. It must be more than 'noticesWithinTiles'.", Minimum = 0, Maximum = 200)]
    public required float GivesUpBeyondTiles { get; init; }

    [DataValue("How it strolls around its home while it has not noticed her.")]
    public required StrollRules Stroll { get; init; }

    [DataValue(
        "How far from her it waits between two attacks. It steps back when she comes much closer.", Minimum = 0, Maximum = 100)]
    public required float WaitsAtTiles { get; init; }

    [DataValue("How it attacks.")]
    public required AttackRules Attack { get; init; }

    [DataValue("What happens when the shovel hits it.")]
    public required EnemyHurtRules Hurt { get; init; }
}

/// <summary>How an enemy strolls around its home.</summary>
internal sealed record StrollRules
{
    [DataValue("How far from home it goes, to each side.", Minimum = 0, Maximum = 100)]
    public required float Tiles { get; init; }

    [DataValue("How long it stands before it goes somewhere else.")]
    public required SecondsRange SecondsOfRest { get; init; }
}

/// <summary>How an enemy attacks.</summary>
internal sealed record AttackRules
{
    [DataValue("How near she must be. Keep it below 5, so that the warning is always on the screen.", Minimum = 0.1, Maximum = 100)]
    public required float StartsWithinTiles { get; init; }

    [DataValue("How long it warns before it attacks. Less is harder.", Minimum = 0.1, Maximum = 10)]
    public required float SecondsOfWarning { get; init; }

    [DataValue(
        "How long before the attack it stops aiming. From then on it attacks to where she was, so she can step aside. Less is harder.",
        Minimum = 0,
        Maximum = 10)]
    public required float SecondsWithoutAiming { get; init; }

    [DataValue("How long it stands still after an attack.", Minimum = 0, Maximum = 20)]
    public required float SecondsAfterAttack { get; init; }

    [DataValue("How long it then waits until it wants to attack again.")]
    public required SecondsRange SecondsUntilNext { get; init; }

    [DataValue(
        "How far beyond its own box it hits, or beyond the box of its spit. More is harder to dodge.", Minimum = 0, Maximum = 5)]
    public required float TilesOfReach { get; init; }

    [DataValue("How its attack pushes her away.")]
    public required KnockBackRules KnockBack { get; init; }
}

/// <summary>What happens when the shovel hits an enemy.</summary>
internal sealed record EnemyHurtRules
{
    [DataValue("How it is pushed away.")]
    public required KnockBackRules KnockBack { get; init; }

    [DataValue("How long it can do nothing, from the hit on.", Minimum = 0, Maximum = 20)]
    public required float SecondsDazed { get; init; }

    [DataValue("Whether a hit stops its warning and its attack, and pushes it away meanwhile.")]
    public required bool StopsAttack { get; init; }
}

/// <summary>A time that is different each time.</summary>
internal sealed record SecondsRange
{
    [DataValue("The shortest time.", Minimum = 0, Maximum = 100)]
    public required float Least { get; init; }

    [DataValue("The longest time. It must not be below 'least'.", Minimum = 0, Maximum = 100)]
    public required float Most { get; init; }
}
