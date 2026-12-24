using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>look.json</c>: all colors, the light and the pictures on the course.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 4, "The colors of everything, the light and the pictures on the course.", MarbleRunJson.Default.LookFile);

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

    [DataValue("The color of the pit, the low ground on which a marble counts as fallen.")]
    public required Color Pit { get; init; }

    [DataValue("The color of a checkpoint and its flag before the marble reaches it.")]
    public required Color Checkpoint { get; init; }

    [DataValue("The color of a checkpoint and its flag after the marble has reached it.")]
    public required Color CheckpointReached { get; init; }

    [DataValue("The color of the light fields of the finish and its flags.")]
    public required Color FinishLight { get; init; }

    [DataValue("The color of the dark fields of the finish and its flags.")]
    public required Color FinishDark { get; init; }

    [DataValue("The flags that mark the checkpoints and the finish.")]
    public required FlagLook Flags { get; init; }

    [DataValue("The light on the course and the marbles.")]
    public required LightLook Light { get; init; }

    [DataValue("The pattern of the marble. It makes the rolling visible.")]
    public required MarbleLook Marble { get; init; }

    [DataValue("The pattern of the marbles that nobody steers.")]
    public required MarbleLook LooseMarbles { get; init; }

    [DataValue("The pictures that can stand on a course, such as trees.")]
    public required SceneryLook Scenery { get; init; }
}

/// <summary>A light that shines from one direction, like the sun, and a softer one from everywhere.</summary>
internal sealed record LightLook
{
    [DataValue("How far the light is to the right. Below 0, it comes from the left.", Minimum = -100, Maximum = 100)]
    public required float Right { get; init; }

    [DataValue(
        "How far the light is up. The higher it is compared with 'right' and 'near', the closer a shadow is under its marble.",
        Minimum = 0.1,
        Maximum = 100)]
    public required float Up { get; init; }

    [DataValue("How far the light is toward the near end. Below 0, it comes from the far end.", Minimum = -100, Maximum = 100)]
    public required float Near { get; init; }

    [DataValue("The color of the light.")]
    public required Color Color { get; init; }

    [DataValue(
        "How strong the light is. Something that gets a light of 1, together with 'ambientStrength', has exactly the color that "
            + "this file gives it.",
        Minimum = 0,
        Maximum = 10)]
    public required float Strength { get; init; }

    [DataValue("The color of the light from everywhere. It is what colors the shadows.")]
    public required Color AmbientColor { get; init; }

    [DataValue("How strong the light from everywhere is. With less of it, the shadows are darker.", Minimum = 0, Maximum = 10)]
    public required float AmbientStrength { get; init; }

    [DataValue(
        "How far from the marble shadows are drawn. A smaller distance makes their edges sharper, but far shadows are missing.",
        Minimum = 1,
        Maximum = 1000)]
    public required float ShadowDistance { get; init; }
}

/// <summary>Pictures that stand on a course. Marbles roll through them.</summary>
internal sealed record SceneryLook
{
    [DataValue("The picture file with all of them.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("Each kind of scenery. The file of a course uses these names.")]
    public required IReadOnlyDictionary<string, SceneryKind> Kinds { get; init; }
}

/// <summary>One kind of scenery, such as a tree.</summary>
internal sealed record SceneryKind
{
    [DataValue("Where it is in the picture file.")]
    public required PicturePart Part { get; init; }

    [DataValue("Its height on the course. A tile is 2 wide.", Minimum = 0.1, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue("How far its lower edge is above the ground.", Minimum = 0, Maximum = 100)]
    public required float Above { get; init; }

    [DataValue("Which way it faces. Only 'upright' stands like a tree and throws a shadow, and 'camera' leans toward the viewer.")]
    public required SpriteFacing Facing { get; init; }
}

/// <summary>The flags of the checkpoints and the finish. Marbles roll through them.</summary>
internal sealed record FlagLook
{
    [DataValue("The color of the poles.")]
    public required Color Pole { get; init; }

    [DataValue("The height of a pole. A tile is 2 wide.", Minimum = 0.1, Maximum = 100)]
    public required float PoleHeight { get; init; }

    [DataValue("The thickness of a pole.", Minimum = 0.01, Maximum = 10)]
    public required float PoleThickness { get; init; }

    [DataValue("How far the cloth reaches from its pole.", Minimum = 0.1, Maximum = 100)]
    public required float ClothWidth { get; init; }

    [DataValue("The height of the cloth.", Minimum = 0.1, Maximum = 100)]
    public required float ClothHeight { get; init; }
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
