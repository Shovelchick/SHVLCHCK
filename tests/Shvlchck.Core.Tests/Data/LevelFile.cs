using System.Text.Json.Serialization;

namespace Shvlchck.Core.Tests.Data;

/// <summary>A pretend data file that uses everything the reader supports.</summary>
internal sealed record LevelFile
{
    public static DataFormat<LevelFile> Format { get; } =
        new("level", version: 2, "One level.", LevelJson.Default.LevelFile);

    /// <summary>A good file. Tests change one part of it.</summary>
    public const string Good = """
        {
          "$schema": "../schemas/level.schema.json",
          "formatVersion": 2,
          "name": "First",
          "isSecret": false,
          "ballSpeed": 7.5,
          "lives": 3,
          "mood": "veryCalm",
          "picture": "art/wall.png",
          "background": "#2B2b2b80",
          "bricks": [
            { "color": "red", "hits": 1 },
            { "color": "blue", "hits": 2 }
          ],
          "scores": { "gold": 300, "silver": 200 }
        }
        """;

    [DataValue("The name.", Pattern = "^[A-Z][a-z]+$", PatternMeaning = "one word with a capital letter")]
    public required string Name { get; init; }

    [DataValue("Whether it is hidden.")]
    public required bool IsSecret { get; init; }

    [DataValue("The speed.", Minimum = 0.5)]
    public required float BallSpeed { get; init; }

    [DataValue("How many lives.", Minimum = 1, Maximum = 9)]
    public required int Lives { get; init; }

    [DataValue("The mood.")]
    public required Mood Mood { get; init; }

    [DataValue("The background.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("The color behind the bricks.")]
    public required Color Background { get; init; }

    [DataValue("The bricks.")]
    public required IReadOnlyList<Brick> Bricks { get; init; }

    [DataValue("The score for each medal.", Minimum = 0)]
    public required IReadOnlyDictionary<string, int> Scores { get; init; }

    [DataValue("A hint, which can be left out.")]
    public string? Hint { get; init; }

    [DataValue("The time limit in seconds. Leave it out for no limit.", Minimum = 1)]
    public int? TimeLimit { get; init; }

    [JsonIgnore]
    public int BrickCount => Bricks.Count;
}

internal sealed record Brick
{
    [DataValue("The color.")]
    public required string Color { get; init; }

    [DataValue("How many hits it takes.", Minimum = 1)]
    public required int Hits { get; init; }
}

[JsonConverter(typeof(DataEnumConverter<Mood>))]
internal enum Mood
{
    VeryCalm,
    Tense,
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(LevelFile))]
internal sealed partial class LevelJson : JsonSerializerContext;
