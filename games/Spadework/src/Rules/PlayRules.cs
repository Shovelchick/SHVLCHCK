using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>Every value of digging, being hurt and touching things. How she runs and jumps is in another file.</summary>
internal sealed record PlayRules
{
    [DataValue("How the shovel digs loose earth.")]
    public required DiggingRules Digging { get; init; }

    [DataValue("What happens when something hurts the hero.")]
    public required HitRules Hits { get; init; }

    [DataValue("How she jumps on a creature.")]
    public required StompingRules Stomping { get; init; }

    [DataValue("How large the things are that she can touch. Each one stands in the middle of its tile, at the bottom.")]
    public required TouchSizes Touching { get; init; }
}

/// <summary>How the shovel digs loose earth.</summary>
internal sealed record DiggingRules
{
    [DataValue(
        "How long it takes until the blade hits the earth in front of her, in seconds. She stands still until then. The moment 'dig' of "
            + "the animation 'dig-front' must be at the same time.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsUntilHitInFront { get; init; }

    [DataValue("The same for the earth below her and the animation 'dig-below'.", Minimum = 0, Maximum = 5)]
    public required float SecondsUntilHitBelow { get; init; }

    [DataValue(
        "How long after the hit the next digging can begin, in seconds. She can already run and jump during this time.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsAfterHit { get; init; }

    [DataValue(
        "How far in front of the middle of her box the blade reaches, in tiles. It must reach out of the box.", Minimum = 0.1, Maximum = 1)]
    public required float ReachTiles { get; init; }

    [DataValue(
        "How far down the stick must point to dig below her, where 1 is all the way. A key or a button is always 1.",
        Minimum = 0.05,
        Maximum = 1)]
    public required float DownToDigBelow { get; init; }
}

/// <summary>What happens when something hurts the hero.</summary>
internal sealed record HitRules
{
    [DataValue("How many hits lead back to the last checkpoint.", Minimum = 1, Maximum = 100)]
    public required int MostHits { get; init; }

    [DataValue(
        "How long nothing hurts her after a hit, and after going back to a checkpoint, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsSafe { get; init; }

    [DataValue("How long she cannot be steered after a hit, in seconds.", Minimum = 0, Maximum = 5)]
    public required float SecondsWithoutControl { get; init; }

    [DataValue("How high a hit throws her, in tiles.", Minimum = 0, Maximum = 10)]
    public required float ThrownTilesHigh { get; init; }

    [DataValue("How fast a hit throws her away from what hurt her, in tiles per second.", Minimum = 0, Maximum = 50)]
    public required float ThrownTilesPerSecond { get; init; }
}

/// <summary>How the hero jumps on a creature.</summary>
internal sealed record StompingRules
{
    [DataValue("How high she bounces off a creature, in tiles.", Minimum = 0, Maximum = 20)]
    public required float BounceTilesHigh { get; init; }

    [DataValue("How high she bounces while the jump button is held, in tiles. Letting go ends it early, as in a jump.", Minimum = 0, Maximum = 20)]
    public required float BounceTilesHighWithJump { get; init; }

    [DataValue(
        "How far below the top of a creature her feet can already be so that it still counts as jumping on it, in tiles. More is easier.",
        Minimum = 0,
        Maximum = 1)]
    public required float TilesBelowTop { get; init; }
}

/// <summary>How large the things in a level are.</summary>
internal sealed record TouchSizes
{
    [DataValue("The part of a tile with spikes that hurts. A little less than the picture is fair.")]
    public required TouchSize Spikes { get; init; }

    [DataValue("A seed. A little more than the picture makes it easy to collect.")]
    public required TouchSize Seed { get; init; }

    [DataValue("The golden egg.")]
    public required TouchSize GoldenEgg { get; init; }

    [DataValue("A checkpoint.")]
    public required TouchSize Checkpoint { get; init; }

    [DataValue("The exit. She must stand on the ground in it.")]
    public required TouchSize Exit { get; init; }
}

/// <summary>How large something is.</summary>
internal sealed record TouchSize
{
    [DataValue("The width in tiles.", Minimum = 0.05, Maximum = 10)]
    public required float TilesWide { get; init; }

    [DataValue("The height in tiles.", Minimum = 0.05, Maximum = 10)]
    public required float TilesHigh { get; init; }
}
