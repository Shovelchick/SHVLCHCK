using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of <c>rules.json</c>: what is the same in every level.</summary>
internal sealed record RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<RulesFile> Format { get; } = new(
        "rules", version: 1, "The rules of Breakout that are the same in every level.", BreakoutJson.Default.RulesFile);

    [DataValue("The levels, in the order in which they are played.", FileExtension = ".json")]
    public required IReadOnlyList<string> Levels { get; init; }

    [DataValue("How many balls the player has for the whole game.", Minimum = 1, Maximum = 9)]
    public required int Lives { get; init; }

    [DataValue("The width of the paddle. The field is 26 wide, and a brick is 2 wide.", Minimum = 1, Maximum = 20)]
    public required float PaddleWidth { get; init; }

    [DataValue("How far the paddle moves in a second with a key or a stick.", Minimum = 1, Maximum = 100)]
    public required float PaddleSpeed { get; init; }

    [DataValue("How far the paddle can move in a second to follow the mouse.", Minimum = 1, Maximum = 200)]
    public required float PaddleMouseSpeed { get; init; }

    [DataValue(
        "The angle in degrees at which the ball leaves the very end of the paddle. 0 is straight up. In the middle of the paddle "
            + "it is always straight up, and in between it is in between.",
        Minimum = 10,
        Maximum = 75)]
    public required float WidestBounceDegrees { get; init; }

    [DataValue("The angle in degrees at which a new ball starts. 0 is straight up, and below 0 is to the left.", Minimum = -75, Maximum = 75)]
    public required float LaunchDegrees { get; init; }
}
