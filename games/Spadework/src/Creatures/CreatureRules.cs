using Shvlchck.Core;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>Every value of the creatures: how large they are and how they move.</summary>
internal sealed record CreatureRules
{
    [DataValue("How fast a creature falls that nothing holds.")]
    public required FallingRules Falling { get; init; }

    [DataValue("How long a creature can still be seen after the hero jumped on it, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsSquashed { get; init; }

    [DataValue("The beetle walks to and fro. It turns around at walls and at the edge of its ground.")]
    public required BeetleRules Beetle { get; init; }

    [DataValue("The frog waits, crouches and hops. It never hops into a wall or a pit.")]
    public required FrogRules Frog { get; init; }

    [DataValue("The bee flies to and fro around its place, and up and down a little.")]
    public required BeeRules Bee { get; init; }
}

/// <summary>How fast a creature falls.</summary>
internal sealed record FallingRules
{
    [DataValue("How much faster it gets in each second, in tiles per second.", Minimum = 1, Maximum = 1000)]
    public required float TilesPerSecondSquared { get; init; }

    [DataValue("The highest speed, in tiles per second.", Minimum = 1, Maximum = 100)]
    public required float MostTilesPerSecond { get; init; }
}

/// <summary>What every kind of creature has.</summary>
internal abstract record CreatureKindRules
{
    [DataValue("The file with its animations.", FileExtension = ".json")]
    public required string Animations { get; init; }

    [DataValue("How large it is, for touching the hero and the ground. It can be at most one tile wide.")]
    public required TouchSize Size { get; init; }

    [DataValue("How long it takes to turn around, in seconds. Its animation 'turn' should take as long.", Minimum = 0, Maximum = 5)]
    public required float SecondsToTurn { get; init; }
}

/// <summary>How the beetle moves.</summary>
internal sealed record BeetleRules : CreatureKindRules
{
    [DataValue("How fast it walks.", Minimum = 0.1, Maximum = 20)]
    public required float TilesPerSecond { get; init; }
}

/// <summary>How the frog moves.</summary>
internal sealed record FrogRules : CreatureKindRules
{
    [DataValue("How long it sits between two hops, in seconds.", Minimum = 0, Maximum = 20)]
    public required float SecondsSitting { get; init; }

    [DataValue(
        "How long it crouches before a hop, in seconds, so that the player can see it coming. Its animation 'crouch' should take as long.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsCrouching { get; init; }

    [DataValue("How high it hops, in tiles.", Minimum = 0.1, Maximum = 10)]
    public required float HopTilesHigh { get; init; }

    [DataValue("How far it hops on flat ground, in tiles.", Minimum = 0, Maximum = 10)]
    public required float HopTilesFar { get; init; }

    [DataValue("After how many hops in one direction it turns around, so that it stays near its place.", Minimum = 1, Maximum = 100)]
    public required int HopsOneWay { get; init; }
}

/// <summary>How the bee moves.</summary>
internal sealed record BeeRules : CreatureKindRules
{
    [DataValue("How far it flies away from its place to each side, in tiles.", Minimum = 0.1, Maximum = 50)]
    public required float TilesToEachSide { get; init; }

    [DataValue("How long it takes to fly to the other end and back, in seconds.", Minimum = 0.5, Maximum = 120)]
    public required float SecondsForRound { get; init; }

    [DataValue("How far it flies up and down from its place, in tiles.", Minimum = 0, Maximum = 10)]
    public required float TilesUpAndDown { get; init; }

    [DataValue("How often it goes up and down in one round.", Minimum = 0, Maximum = 50)]
    public required int WavesInRound { get; init; }
}
