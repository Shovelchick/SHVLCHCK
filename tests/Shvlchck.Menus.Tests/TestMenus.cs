using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Menus.Tests;

[JsonConverter(typeof(DataEnumConverter<TestAction>))]
internal enum TestAction
{
    Play,
    Quit,
}

/// <summary>A data file with a screen, to test that a game can read one with its own actions.</summary>
internal sealed record TestMenusFile
{
    public static DataFormat<TestMenusFile> Format { get; } = new(
        "test-menus", version: 1, "Menus for a test.", TestMenusJson.Default.TestMenusFile);

    [DataValue("The look.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The screen.")]
    public required TestScreen Screen { get; init; }

    [DataValue("The texts for damaged files.")]
    public required PlayerFileTexts PlayerFiles { get; init; }
}

/// <summary>A screen with a value that only this game has.</summary>
internal sealed record TestScreen : MenuScreen<TestAction>
{
    [DataValue("Where a list is.")]
    public float? ListTop { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(TestMenusFile))]
internal sealed partial class TestMenusJson : JsonSerializerContext;

/// <summary>A menu with round numbers. The lines are from 100 to 500, and 50 high. The first one starts at 200.</summary>
internal static class TestMenus
{
    public static ScreenSize ScreenSize { get; } = new(600, 400);

    public static PlayerSettings NewPlayer { get; } = new() { MusicVolume = 50, EffectsVolume = 80, IsFullScreen = false };

    /// <summary>The slider of the second line is from 250 to 450.</summary>
    public static MenuStyle Style { get; } = new()
    {
        Font = "fonts/plain.json",
        DesignWidth = 600f,
        DesignHeight = 400f,
        Shade = Color.Black,
        Heading = new TextStyle { LineHeight = 40f, Color = Color.White },
        Note = new TextStyle { LineHeight = 20f, Color = Color.White },
        Item = new TextStyle { LineHeight = 30f, Color = Color.White },
        SelectedColor = Color.White,
        SelectedRowColor = Color.Black,
        RowWidth = 400f,
        RowHeight = 50f,
        RowMargin = 10f,
        Slider = new SliderStyle { Width = 200f, Height = 10f, RightSpace = 50f, EmptyColor = Color.Black, FullColor = Color.White },
        VolumeStep = 20,
        On = "On",
        Off = "Off",
    };

    /// <summary>The lines are: play, the volume of the music, full screen and quit.</summary>
    public static TestScreen Screen { get; } = new()
    {
        Heading = "Test",
        HeadingTop = 10f,
        NoteTop = 100f,
        ItemsTop = 200f,
        Items =
        [
            new MenuItem<TestAction> { Text = "Play", Action = TestAction.Play },
            new MenuItem<TestAction> { Text = "Music", Setting = MenuSetting.MusicVolume },
            new MenuItem<TestAction> { Text = "Full screen", Setting = MenuSetting.FullScreen },
            new MenuItem<TestAction> { Text = "Quit", Action = TestAction.Quit },
        ],
    };
}
