using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>The contents of <c>enemies.json</c>.</summary>
internal sealed record EnemiesFile
{
    public static DataFormat<EnemiesFile> Format { get; } = new(
        "enemies", version: 1, "The enemies of each kind.", EnemiesJson.Default.EnemiesFile);

    [DataValue("The enemies by name.")]
    public required IReadOnlyDictionary<string, Enemy> Enemies { get; init; }
}

internal sealed record Enemy
{
    [DataValue("How many hits it takes.", Minimum = 1, Maximum = 100)]
    public required int Health { get; init; }

    [DataValue("How it moves.")]
    public required EnemyMovement Movement { get; init; }

    [DataValue("The color.")]
    public required Color Color { get; init; }

    // Not required, and nullable: a file can leave it out.
    [DataValue("How many points it gives. 0 if it is left out.", Minimum = 0)]
    public int? Points { get; init; }
}

[JsonConverter(typeof(DataEnumConverter<EnemyMovement>))]
internal enum EnemyMovement
{
    Walks,
    FliesInCircles,
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(EnemiesFile))]
internal sealed partial class EnemiesJson : JsonSerializerContext;
