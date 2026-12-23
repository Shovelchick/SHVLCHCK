using System.Text.Json.Serialization;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The code that .NET generates for reading the game's own data files.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(FieldFile))]
[JsonSerializable(typeof(RulesFile))]
[JsonSerializable(typeof(BricksFile))]
[JsonSerializable(typeof(LevelFile))]
[JsonSerializable(typeof(LookFile))]
internal sealed partial class BreakoutJson : JsonSerializerContext;
