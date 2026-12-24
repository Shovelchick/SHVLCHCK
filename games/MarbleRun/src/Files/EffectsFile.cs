using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>effects.json</c>: the dust and the sparks. They are only seen, and never change the game.</summary>
internal sealed record EffectsFile
{
    public const string FileName = "effects.json";

    public static DataFormat<EffectsFile> Format { get; } = new(
        "effects", version: 1, "The dust and the sparks of Marble Run. They never change the game.", MarbleRunJson.Default.EffectsFile);

    [DataValue("The picture file with all of them. They are white there, and get their color here.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("The most little pictures at once. When there are that many, no new ones appear.", Minimum = 0, Maximum = 2000)]
    public required int MostAtOnce { get; init; }

    [DataValue(
        "A hit that changes the marble's speed by less than this many units per second makes no dust and no sparks.",
        Minimum = 0,
        Maximum = 100)]
    public required float WeakestHit { get; init; }

    [DataValue("The marble raises dust when it rolls faster than this, in units per second. A tile is 2 wide.", Minimum = 0, Maximum = 100)]
    public required float DustSpeed { get; init; }

    [DataValue("How far the marble rolls from one puff of dust to the next.", Minimum = 0.1, Maximum = 100)]
    public required float DustDistance { get; init; }

    [DataValue("The marble rolls fast.")]
    public required Burst Dust { get; init; }

    [DataValue("The marble lands on the ground or on a platform.")]
    public required Burst Landing { get; init; }

    [DataValue("The marble hits a wall or another marble.")]
    public required Burst Hit { get; init; }

    [DataValue("The marble hits a bumper.")]
    public required Burst Bumper { get; init; }

    [DataValue("The marble reaches a new checkpoint.")]
    public required Burst Checkpoint { get; init; }

    [DataValue("The marble reaches the finish.")]
    public required Burst Finish { get; init; }

    [DataValue("The marble is back on the course after a fall.")]
    public required Burst Return { get; init; }
}

/// <summary>Several little pictures that fly apart from one place and fade.</summary>
internal sealed record Burst
{
    [DataValue("Where the little picture is in the picture file.")]
    public required PicturePart Part { get; init; }

    [DataValue("The color. An alpha below ff makes it see-through from the start, such as #ffffff80.")]
    public required Color Color { get; init; }

    [DataValue("How many there are.", Minimum = 0, Maximum = 200)]
    public required int Count { get; init; }

    [DataValue("How long they are seen, in seconds.", Minimum = 0.05, Maximum = 10)]
    public required float Seconds { get; init; }

    [DataValue("How large each one is in the beginning. The marble is 1 wide.", Minimum = 0, Maximum = 10)]
    public required float Size { get; init; }

    [DataValue("How large each one is at its end.", Minimum = 0, Maximum = 10)]
    public required float EndSize { get; init; }

    [DataValue("How fast they fly apart along the ground, in units per second.", Minimum = 0, Maximum = 100)]
    public required float Speed { get; init; }

    [DataValue("How fast they fly up, in units per second.", Minimum = 0, Maximum = 100)]
    public required float UpwardSpeed { get; init; }

    [DataValue("How strongly they are pulled down, in units per second for each second. The marble has 'gravity' in feel.json.", Minimum = 0, Maximum = 100)]
    public required float Gravity { get; init; }
}
