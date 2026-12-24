using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>look.json</c>: all colors.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 2, "The colors of everything.", MarbleRunJson.Default.LookFile);

    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue("The color of every second tile of the ground, like the light fields of a chessboard.")]
    public required Color LightTiles { get; init; }

    [DataValue("The color of the other tiles.")]
    public required Color DarkTiles { get; init; }

    [DataValue("The color of the sides of the ground.")]
    public required Color GroundSides { get; init; }

    [DataValue("The color of the walls.")]
    public required Color Walls { get; init; }

    [DataValue("The color of the moving platforms.")]
    public required Color Platforms { get; init; }

    [DataValue("The color of the bumpers.")]
    public required Color Bumpers { get; init; }

    [DataValue("Where the light comes from. It makes slopes and sides lighter or darker.")]
    public required LightLook Light { get; init; }

    [DataValue("The pattern of the marble. It makes the rolling visible.")]
    public required MarbleLook Marble { get; init; }

    [DataValue("The pattern of the marbles that nobody steers.")]
    public required MarbleLook LooseMarbles { get; init; }
}

/// <summary>A simple light without shadows. A later step replaces it with a real one.</summary>
internal sealed record LightLook
{
    [DataValue("How far the light is to the right. Below 0, it comes from the left.", Minimum = -100, Maximum = 100)]
    public required float Right { get; init; }

    [DataValue("How far the light is up.", Minimum = 0.1, Maximum = 100)]
    public required float Up { get; init; }

    [DataValue("How far the light is toward the near end. Below 0, it comes from the far end.", Minimum = -100, Maximum = 100)]
    public required float Near { get; init; }

    [DataValue(
        "How bright a side is that faces away from the light. 1 is as bright as a side that faces the light.", Minimum = 0, Maximum = 1)]
    public required float Darkest { get; init; }
}

/// <summary>Fields in two colors, like on a globe with a chessboard on it.</summary>
internal sealed record MarbleLook
{
    [DataValue("The first color of the fields.")]
    public required Color FirstColor { get; init; }

    [DataValue("The second color of the fields.")]
    public required Color SecondColor { get; init; }

    [DataValue("How many fields there are around the marble. It must be an even number, or two fields of one color meet.", Minimum = 2, Maximum = 32)]
    public required int FieldsAround { get; init; }

    [DataValue("How many fields there are from its top to its bottom.", Minimum = 1, Maximum = 16)]
    public required int FieldsDown { get; init; }

    [DataValue("How round the marble is: the number of sides around it.", Minimum = 4, Maximum = 256)]
    public required int Sides { get; init; }
}
