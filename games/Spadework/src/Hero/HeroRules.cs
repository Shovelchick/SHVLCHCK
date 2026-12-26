using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Hero;

/// <summary>Decides when which animation of the hero shows. Nothing here changes how she moves.</summary>
internal sealed record HeroRules
{
    [DataValue("The file with her animations.", FileExtension = ".json")]
    public required string Animations { get; init; }

    [DataValue("From this strength of the stick on, she runs. Below it she walks. A key always has the full strength 1.", Minimum = 0, Maximum = 1)]
    public required float RunsFromStrength { get; init; }

    [DataValue("Below this speed she counts as standing, for example against a wall.", Minimum = 0.01, Maximum = 10)]
    public required float StandsBelowTilesPerSecond { get; init; }

    [DataValue("From this speed on, she brakes with a foot when she turns around. Below it she only turns.", Minimum = 0, Maximum = 100)]
    public required float BrakesFromTilesPerSecond { get; init; }

    [DataValue("When she rises more slowly than this, the picture for the top of a jump begins.", Minimum = 0, Maximum = 100)]
    public required float TopBelowTilesPerSecond { get; init; }

    [DataValue("From this falling speed on, she goes down on her knees when she lands. Below it she lands softly.", Minimum = 0, Maximum = 100)]
    public required float LandsHardFromTilesPerSecond { get; init; }

    [DataValue(
        "How long she runs on in the air after an edge before she looks as if she falls. Small steps down then look calm.",
        Minimum = 0,
        Maximum = 1)]
    public required float SecondsBeforeFalling { get; init; }
}
