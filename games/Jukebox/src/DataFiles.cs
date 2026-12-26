using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>The contents of <c>music.json</c>: what the jukebox plays.</summary>
internal sealed record MusicFile
{
    public const string FileName = "music.json";

    public static DataFormat<MusicFile> Format { get; } = new(
        "music", version: 1, "What the jukebox plays.", JukeboxJson.Default.MusicFile);

    [DataValue("The songs that come with the jukebox, in the order of the menu. The first one plays at the start.")]
    public required IReadOnlyList<ShippedSong> Songs { get; init; }

    [DataValue(
        "The state of the game in which every song starts, also one that the player drags onto the window.",
        Pattern = "^(exploration|combat|low health|safe|stealth|chase|boss|paused)$",
        PatternMeaning = "a state that every song has: exploration, combat, low health, safe, stealth, chase, boss or paused")]
    public required string State { get; init; }
}

/// <summary>A song that comes with the jukebox.</summary>
internal sealed record ShippedSong
{
    [DataValue("The song.", FileExtension = ".song")]
    public required string File { get; init; }

    [DataValue("The name of the song that the player sees.")]
    public required string Title { get; init; }
}

/// <summary>The contents of <c>look.json</c>. The unit is the engine's unit, and the picture is 10 units high.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "The places, sizes, colors and texts of everything in the picture.", JukeboxJson.Default.LookFile);

    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue(
        "The width that is always visible, also in a narrow window. The picture is 10 units high in a wide one.",
        Minimum = 1, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("The font of all texts.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The line with the name of the song.")]
    public required LineLook Title { get; init; }

    [DataValue("The line with the section, the bar and the beat.")]
    public required LineLook Position { get; init; }

    [DataValue("The words in the line with the section, the bar and the beat.")]
    public required PositionWords PositionWords { get; init; }

    [DataValue("The line with the changes that wait for the next beat or bar.")]
    public required LineLook Waiting { get; init; }

    [DataValue("The words in the line with the changes that wait.")]
    public required WaitingWords WaitingWords { get; init; }

    [DataValue("The line that says why a file cannot be played. It takes the place of the changes that wait.")]
    public required LineLook Message { get; init; }

    [DataValue("The seconds until that line goes away.", Minimum = 0.1, Maximum = 600)]
    public required float MessageSeconds { get; init; }

    [DataValue("The words that say why a file cannot be played.")]
    public required DropWords DropWords { get; init; }

    [DataValue("The line that is there when there is no message and no change waits.")]
    public required LineLook Hint { get; init; }

    [DataValue("The text of that line.")]
    public required string HintText { get; init; }

    [DataValue("The most characters of a file's name that are shown. A longer one ends in three dots.", Minimum = 4, Maximum = 200)]
    public required int LongestFileName { get; init; }

    [DataValue("The name of a file when the font can draw none of its characters.")]
    public required string UnnamedSong { get; init; }

    [DataValue("What all bars have in common. Each one shows how loud a layer is.")]
    public required BarsLook Bars { get; init; }

    [DataValue("The name and the color of each layer.")]
    public required LayerLooks Layers { get; init; }
}

/// <summary>A line of text. Its middle is the middle of the picture.</summary>
internal sealed record LineLook
{
    [DataValue("The top of the line. 5 is the top of the picture, and -5 is the bottom.", Minimum = -100, Maximum = 100)]
    public required float Top { get; init; }

    [DataValue("The height of the line.", Minimum = 0.1, Maximum = 10)]
    public required float Height { get; init; }

    [DataValue("The color of the text.")]
    public required Color Color { get; init; }
}

/// <summary>The words that tell where the song is, such as "Part A    Bar 3    Beat 2".</summary>
internal sealed record PositionWords
{
    [DataValue("The name of the intro.")]
    public required string Intro { get; init; }

    [DataValue("The name of section A.")]
    public required string A { get; init; }

    [DataValue("The name of section B.")]
    public required string B { get; init; }

    [DataValue("The name of section C.")]
    public required string C { get; init; }

    [DataValue("The name of the break.")]
    public required string Break { get; init; }

    [DataValue("The name of the outro.")]
    public required string Outro { get; init; }

    [DataValue("The word before the number of the bar.")]
    public required string Bar { get; init; }

    [DataValue("The word before the number of the beat.")]
    public required string Beat { get; init; }

    [DataValue("What is shown instead when the song has ended.")]
    public required string Ended { get; init; }

    public string Describe(SongPosition position)
    {
        return $"{GetName(position.Section)}    {Bar} {position.Bar}    {Beat} {position.Beat}";
    }

    private string GetName(SongSection section)
    {
        return section switch
        {
            SongSection.Intro => Intro,
            SongSection.A => A,
            SongSection.B => B,
            SongSection.C => C,
            SongSection.Break => Break,
            SongSection.Outro => Outro,
            _ => throw new ArgumentOutOfRangeException(nameof(section), section, "This section has no name."),
        };
    }
}

/// <summary>The words that tell what waits, such as "Next beat: Victory    Next bar: Combat, Break".</summary>
internal sealed record WaitingWords
{
    [DataValue("The words before the stinger that waits for the next beat.")]
    public required string NextBeat { get; init; }

    [DataValue("The words before the state and the section that wait for the next bar.")]
    public required string NextBar { get; init; }

    /// <returns>The line, which is empty when nothing waits.</returns>
    public string Describe(IEnumerable<JukeboxButton> buttons)
    {
        ILookup<ButtonTiming, string> texts = buttons.Where(button => button.IsWaiting()).ToLookup(button => button.Timing, button => button.Text);
        return string.Join("    ", ListParts(texts));
    }

    private IEnumerable<string> ListParts(ILookup<ButtonTiming, string> texts)
    {
        if (texts.Contains(ButtonTiming.NextBeat))
        {
            yield return $"{NextBeat} {string.Join(", ", texts[ButtonTiming.NextBeat])}";
        }

        if (texts.Contains(ButtonTiming.NextBar))
        {
            yield return $"{NextBar} {string.Join(", ", texts[ButtonTiming.NextBar])}";
        }
    }
}

/// <summary>What the player reads when a file that was dragged onto the window cannot be played. {file} is its name.</summary>
internal sealed record DropWords
{
    [DataValue("For a file that is not a project of the Soundtrack Editor. {file} is the name of the file.")]
    public required string NotASong { get; init; }

    [DataValue("For a project from an older version of the Soundtrack Editor. {file} is the name of the file.")]
    public required string Older { get; init; }

    [DataValue("For a project from a newer version of the Soundtrack Editor. {file} is the name of the file.")]
    public required string Newer { get; init; }

    [DataValue("For a project with mistakes. {file} is the name of the file.")]
    public required string Damaged { get; init; }

    [DataValue("For a folder, or a file that is too large or cannot be opened. {file} is the name of the file.")]
    public required string Unreadable { get; init; }

    /// <param name="errorCode">The code of the engine's error. docs/TROUBLESHOOTING.md has all of them.</param>
    /// <param name="fileName">The name of the file, which the font can draw.</param>
    public string Describe(string errorCode, string fileName)
    {
        string words = errorCode switch
        {
            "SHV4004" => Unreadable,
            "SHV7004" => NotASong,
            "SHV7005" => Older,
            "SHV7006" => Newer,
            _ => Damaged,
        };
        return words.Replace("{file}", fileName, StringComparison.Ordinal);
    }
}

/// <summary>What all bars have in common.</summary>
internal sealed record BarsLook
{
    [DataValue("The distance from the middle of one bar to the middle of the next one.", Minimum = 0.1, Maximum = 100)]
    public required float Spacing { get; init; }

    [DataValue("The width of a bar.", Minimum = 0.1, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("The height of a bar when its layer is as loud as possible.", Minimum = 0.1, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue("The bottom of the bars. -5 is the bottom of the picture.", Minimum = -100, Maximum = 100)]
    public required float Bottom { get; init; }

    [DataValue("The color of the part that is not filled.")]
    public required Color EmptyColor { get; init; }

    [DataValue(
        "The loudness of a layer whose bar is just empty, in decibels. 0 is as loud as possible, and -6 is half of that.",
        Minimum = -120, Maximum = -1)]
    public required float QuietestDecibels { get; init; }

    [DataValue("The seconds that a full bar takes to fall to its bottom when the layer gets silent.", Minimum = 0.01, Maximum = 60)]
    public required float SecondsToFall { get; init; }

    [DataValue("The distance from the bottom of a bar to the top of its name.", Minimum = 0, Maximum = 10)]
    public required float NameDistance { get; init; }

    [DataValue("The height of the names.", Minimum = 0.1, Maximum = 10)]
    public required float NameHeight { get; init; }

    [DataValue("The color of the names.")]
    public required Color NameColor { get; init; }
}

/// <summary>The look of every layer. The bars stand in this order, from left to right.</summary>
internal sealed record LayerLooks
{
    [DataValue("The drums.")]
    public required LayerLook Drums { get; init; }

    [DataValue("The bass.")]
    public required LayerLook Bass { get; init; }

    [DataValue("The harmony.")]
    public required LayerLook Harmony { get; init; }

    [DataValue("The melody.")]
    public required LayerLook Melody { get; init; }

    [DataValue("The percussion.")]
    public required LayerLook Percussion { get; init; }

    [DataValue("The pad.")]
    public required LayerLook Pad { get; init; }

    [DataValue("The counter-melody.")]
    public required LayerLook CounterMelody { get; init; }

    public LayerLook this[SongLayer layer] => layer switch
    {
        SongLayer.Drums => Drums,
        SongLayer.Bass => Bass,
        SongLayer.Harmony => Harmony,
        SongLayer.Melody => Melody,
        SongLayer.Percussion => Percussion,
        SongLayer.Pad => Pad,
        SongLayer.CounterMelody => CounterMelody,
        _ => throw new ArgumentOutOfRangeException(nameof(layer), layer, "This layer has no look."),
    };
}

/// <summary>The look of one layer.</summary>
internal sealed record LayerLook
{
    [DataValue("The name below the bar.")]
    public required string Name { get; init; }

    [DataValue("The color of the bar.")]
    public required Color Color { get; init; }
}

/// <summary>The code that .NET generates for reading and writing these files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(MusicFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(ButtonsFile))]
[JsonSerializable(typeof(MenusFile))]
internal sealed partial class JukeboxJson : JsonSerializerContext;
