using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Starter;

/// <summary>The contents of <c>rules.json</c>. The unit is the engine's unit, and the picture is 10 units high.</summary>
internal sealed record RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<RulesFile> Format { get; } = new(
        "rules", version: 1, "The numbers that change how the game plays.", StarterJson.Default.RulesFile);

    [DataValue("How long a round lasts.", Minimum = 1, Maximum = 3600)]
    public required float SecondsPerRound { get; init; }

    [DataValue("The width of the field. Its middle is the middle of the picture.", Minimum = 1, Maximum = 100)]
    public required float FieldWidth { get; init; }

    [DataValue("The height of the field. The picture is 10 units high.", Minimum = 1, Maximum = 100)]
    public required float FieldHeight { get; init; }

    [DataValue("The width and height of the thing that the player steers.", Minimum = 0.1, Maximum = 100)]
    public required float PlayerSize { get; init; }

    [DataValue("How far it moves in one second.", Minimum = 0.1, Maximum = 1000)]
    public required float PlayerSpeed { get; init; }
}

/// <summary>The contents of <c>art/look.json</c>: how everything looks and sounds while playing.</summary>
internal sealed record LookFile
{
    public const string FileName = "art/look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "How everything in the game looks and sounds while playing.", StarterJson.Default.LookFile);

    [DataValue("The picture that holds all the parts.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("Where the thing that the player steers is in the picture.")]
    public required PicturePart PlayerPart { get; init; }

    [DataValue("Where the plain square for the field is in the picture.")]
    public required PicturePart FieldPart { get; init; }

    [DataValue("The color around the field.")]
    public required Color Background { get; init; }

    [DataValue("The color of the field.")]
    public required Color FieldColor { get; init; }

    [DataValue("The color of the thing that the player steers. The picture is gray.")]
    public required Color PlayerColor { get; init; }

    [DataValue("The font of the texts while playing.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The color of the texts while playing.")]
    public required Color TextColor { get; init; }

    [DataValue("The height of the line with the time.", Minimum = 0.1, Maximum = 10)]
    public required float TextLineHeight { get; init; }

    [DataValue("The top of the line with the time. 5 is the top of the picture.", Minimum = -100, Maximum = 100)]
    public required float TextTop { get; init; }

    [DataValue("The line with the time. {seconds} is replaced by the seconds that are left.")]
    public required string TimeLeftText { get; init; }

    [DataValue("The sound when the thing runs into an edge.", FileExtension = ".wav")]
    public required string BumpSound { get; init; }
}

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    Play,
    Continue,
    Title,
    Licenses,
    Quit,
}

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of all menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the game.", StarterJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The first screen.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The pause menu.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    [DataValue("The screen after a round. {bumps} in its note is replaced by the number of bumps.")]
    public required MenuScreen<MenuAction> Result { get; init; }

    [DataValue("What the menus say when the player's settings are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }
}

/// <summary>The code that .NET generates for reading and writing these files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(RulesFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(MenusFile))]
internal sealed partial class StarterJson : JsonSerializerContext;
