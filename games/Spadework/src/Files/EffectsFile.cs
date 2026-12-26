using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>effects.json</c>: the dust, earth and sparks. They are only seen, and never change the game.</summary>
internal sealed record EffectsFile
{
    public const string FileName = "effects.json";

    public static DataFormat<EffectsFile> Format { get; } = new(
        "effects", version: 1, "The dust, earth and sparks of Spadework. They never change the game.", SpadeworkJson.Default.EffectsFile);

    [DataValue("The most little squares at once. When there are that many, no new ones appear.", Minimum = 0, Maximum = 2000)]
    public required int MostAtOnce { get; init; }

    [DataValue("A step raises dust when she runs at least this fast, in tiles per second.", Minimum = 0, Maximum = 100)]
    public required float DustFromTilesPerSecond { get; init; }

    [DataValue("A step while she runs.")]
    public required Burst Step { get; init; }

    [DataValue("She jumps off the ground.")]
    public required Burst Jump { get; init; }

    [DataValue("She lands.")]
    public required Burst Landing { get; init; }

    [DataValue("The blade takes loose earth away.")]
    public required Burst Earth { get; init; }

    [DataValue("The blade hits ground that never breaks.")]
    public required Burst Sparks { get; init; }

    [DataValue("She jumps on a creature.")]
    public required Burst Stomp { get; init; }

    [DataValue("Something hurts her.")]
    public required Burst Hurt { get; init; }

    [DataValue("She collects a seed.")]
    public required Burst Seed { get; init; }

    [DataValue("She finds the golden egg.")]
    public required Burst GoldenEgg { get; init; }

    [DataValue("She reaches a checkpoint.")]
    public required Burst Checkpoint { get; init; }

    [DataValue("She reaches the exit.")]
    public required Burst Exit { get; init; }

    [DataValue("She is back at the checkpoint after a fall or her last hit.")]
    public required Burst Return { get; init; }
}

/// <summary>Several little squares that fly apart from one place and fade.</summary>
internal sealed record Burst
{
    [DataValue("The color. An alpha below ff makes it see-through from the start, such as #ffffff80.")]
    public required Color Color { get; init; }

    [DataValue("A second color that every other square has. Leave it out for one color.")]
    public Color? OtherColor { get; init; }

    [DataValue("How many there are.", Minimum = 0, Maximum = 200)]
    public required int Count { get; init; }

    [DataValue("The width and height of each square, in pixels of the art.", Minimum = 1, Maximum = 32)]
    public required int Pixels { get; init; }

    [DataValue("The longest time that a square is seen, in seconds.", Minimum = 0.05, Maximum = 10)]
    public required float Seconds { get; init; }

    [DataValue("How far from the place of the burst a square can start, to the left or right, in tiles.", Minimum = 0, Maximum = 10)]
    public required float Spread { get; init; }

    [DataValue("The fastest that they fly to the left or right, in tiles per second.", Minimum = 0, Maximum = 100)]
    public required float Speed { get; init; }

    [DataValue("The fastest that they fly up, in tiles per second.", Minimum = 0, Maximum = 100)]
    public required float UpwardSpeed { get; init; }

    [DataValue("How strongly they are pulled down, in tiles per second for each second.", Minimum = 0, Maximum = 200)]
    public required float Gravity { get; init; }
}
