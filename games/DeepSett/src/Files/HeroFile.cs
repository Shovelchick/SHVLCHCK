using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>hero.json</c>: when the hero shows which movement. None of it changes how she is steered.</summary>
internal sealed record HeroFile
{
    public const string FileName = "hero.json";

    public static DataFormat<HeroFile> Format { get; } = new(
        "hero",
        version: 1,
        "When the hero shows which movement. None of it changes where she walks or how fast. walk.json does that.",
        DeepSettJson.Default.HeroFile);

    [DataValue("The animations of standing, walking and running. The art program makes this file.", FileExtension = ".json")]
    public required string MovingAnimations { get; init; }

    [DataValue("The animations of everything else that she does. The art program makes this file.", FileExtension = ".json")]
    public required string ActionAnimations { get; init; }

    [DataValue("From this speed on she runs, in tiles per second.", Minimum = 0, Maximum = 100)]
    public required float RunsFrom { get; init; }

    [DataValue(
        "Below this speed she walks again. It is lower than 'runsFrom', so that a stick between the two does not make her change all the time.",
        Minimum = 0,
        Maximum = 100)]
    public required float WalksBelow { get; init; }

    [DataValue(
        "How long the picture takes to turn to the other side, in seconds. She already walks there meanwhile.", Minimum = 0.01, Maximum = 2)]
    public required float SecondsToTurnAround { get; init; }

    [DataValue(
        "When she stops and goes on within this many pictures, she takes up the step that she was in, instead of beginning a new one.",
        Minimum = 0,
        Maximum = 60)]
    public required int PicturesToResume { get; init; }
}
