using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>How the hero fights. Distances are in tiles, and times in seconds.</summary>
internal sealed record FightRules
{
    [DataValue("How many hits she can take. The last one beats her.", Minimum = 1, Maximum = 100)]
    public required int MostHits { get; init; }

    [DataValue("The swing of the shovel.")]
    public required SwingRules Swing { get; init; }

    [DataValue("The roll that dodges.")]
    public required RollRules Roll { get; init; }

    [DataValue("What happens to her when something hits her.")]
    public required HurtRules Hurt { get; init; }

    [DataValue(
        "How long a press of a button still counts when she cannot do it yet. More forgives pressing early, and too much makes her do "
            + "things that the player no longer wants.",
        Minimum = 0,
        Maximum = 1)]
    public required float SecondsRemembered { get; init; }

    [DataValue(
        "How long everything stands still when a blow lands, which makes it feel heavy. 0 turns it off.", Minimum = 0, Maximum = 0.5)]
    public required float SecondsOfImpact { get; init; }

    [DataValue("How long she lies there after the last hit, until the area starts again.", Minimum = 0.1, Maximum = 20)]
    public required float SecondsBeaten { get; init; }
}

/// <summary>The swing of the shovel.</summary>
internal sealed record SwingRules
{
    [DataValue("The wind-up: how long it takes from the button to the first moment that can hit.", Minimum = 0, Maximum = 2)]
    public required float SecondsBeforeHit { get; init; }

    [DataValue("How long the blade can hit. Its streak shows for exactly this time.", Minimum = 0.02, Maximum = 2)]
    public required float SecondsOfHit { get; init; }

    [DataValue("How long she needs after that until she can swing again or walk at full speed.", Minimum = 0, Maximum = 2)]
    public required float SecondsAfterHit { get; init; }

    [DataValue("How much of her speed is left while she swings. 0 makes her stand still, and 1 does not slow her down.", Minimum = 0, Maximum = 1)]
    public required float SpeedShare { get; init; }

    [DataValue(
        "How far the blade hits, from the middle of the box at her feet. The area is a circle that is cut off behind her.",
        Minimum = 0.1,
        Maximum = 20)]
    public required float TilesOfReach { get; init; }

    [DataValue("How far behind her middle the circle is cut off. More also hits what stands right beside her.", Minimum = 0, Maximum = 20)]
    public required float TilesBehind { get; init; }
}

/// <summary>The roll that dodges.</summary>
internal sealed record RollRules
{
    [DataValue("How far she rolls when nothing is in the way.", Minimum = 0, Maximum = 20)]
    public required float Tiles { get; init; }

    [DataValue("How long the roll takes. She cannot be steered meanwhile.", Minimum = 0.05, Maximum = 5)]
    public required float Seconds { get; init; }

    [DataValue("How fast she still is at the end of the roll, as a part of the speed at its start.", Minimum = 0, Maximum = 1)]
    public required float EndSpeedShare { get; init; }

    [DataValue(
        "How long nothing can hurt her, from the start of the roll. More than 'seconds' makes no difference.", Minimum = 0, Maximum = 5)]
    public required float SecondsSafe { get; init; }

    [DataValue("How long she needs after a roll until she can roll again.", Minimum = 0, Maximum = 5)]
    public required float SecondsUntilNext { get; init; }
}

/// <summary>What happens to the hero when something hits her.</summary>
internal sealed record HurtRules
{
    [DataValue("How long the player cannot steer her.", Minimum = 0, Maximum = 5)]
    public required float SecondsWithoutControl { get; init; }

    [DataValue("How long nothing can hurt her again, from the hit on. She blinks meanwhile.", Minimum = 0, Maximum = 20)]
    public required float SecondsSafe { get; init; }
}

/// <summary>How a blow pushes somebody away. The push is fast at first and slows down to nothing.</summary>
internal sealed record KnockBackRules
{
    [DataValue("How far, when nothing is in the way. Walls stop it.", Minimum = 0, Maximum = 20)]
    public required float Tiles { get; init; }

    [DataValue("How long it takes.", Minimum = 0.02, Maximum = 5)]
    public required float Seconds { get; init; }
}
