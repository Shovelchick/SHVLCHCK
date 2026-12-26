using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of <c>colors.json</c>.</summary>
internal sealed record ColorsFile
{
    public const string FileName = "colors.json";

    public static DataFormat<ColorsFile> Format { get; } = new(
        "colors", version: 1, "The colors of a puppet.", ArtJson.Default.ColorsFile);

    [DataValue("The color of the line around the whole puppet.")]
    public required Color Outline { get; init; }

    [DataValue(
        "The colors of each material, by its name. The parts of the puppet use these names. The light comes from above, so 'light' "
            + "is on top, 'dark' is below, and 'line' is between two parts.")]
    public required IReadOnlyDictionary<string, MaterialColors> Materials { get; init; }

    [DataValue("Where the light comes from.")]
    public required LightDirection Light { get; init; }
}

/// <summary>The colors of one material.</summary>
internal sealed record MaterialColors
{
    [DataValue("Where one part ends in front of another one.")]
    public required Color Line { get; init; }

    [DataValue("The shadow.")]
    public required Color Dark { get; init; }

    [DataValue("Most of the material.")]
    public required Color Middle { get; init; }

    [DataValue("Where the light falls.")]
    public required Color Light { get; init; }

    /// <summary>Gets the color for a tone.</summary>
    public Color Get(Tone tone)
    {
        return tone switch
        {
            Tone.Line => Line,
            Tone.Dark => Dark,
            Tone.Middle => Middle,
            _ => Light,
        };
    }
}

/// <summary>How bright a part of a material is, from dark to light.</summary>
[JsonConverter(typeof(DataEnumConverter<Tone>))]
internal enum Tone
{
    Line,
    Dark,
    Middle,
    Light,
}

/// <summary>Where the light comes from, and where it makes round parts light and dark.</summary>
internal sealed record LightDirection
{
    [DataValue("How far it comes from the front, where the person looks. Below 0 it comes from behind.", Minimum = -1, Maximum = 1)]
    public required float X { get; init; }

    [DataValue("How far it comes from above.", Minimum = -1, Maximum = 1)]
    public required float Y { get; init; }

    [DataValue("How far it comes from the viewer.", Minimum = 0.01, Maximum = 1)]
    public required float Z { get; init; }

    [DataValue(
        "How directly the light must hit a surface to make it light. 1 is straight on, and 0 is only along it.", Minimum = -1, Maximum = 1)]
    public required float LightAbove { get; init; }

    [DataValue("Below this, a surface is dark.", Minimum = -1, Maximum = 1)]
    public required float DarkBelow { get; init; }
}
