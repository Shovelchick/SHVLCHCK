using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>The contents of <c>menus.json</c>.</summary>
internal sealed record MenusFile
{
    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the game.", MenusFileJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The first screen.")]
    public required MenuScreen<MenuAction> Title { get; init; }
}

[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    Play,
    Quit,
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(MenusFile))]
internal sealed partial class MenusFileJson : JsonSerializerContext;
