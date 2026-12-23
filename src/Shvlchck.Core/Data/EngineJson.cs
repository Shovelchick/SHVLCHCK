using System.Text.Json.Serialization;
using Shvlchck.Core.Input;

namespace Shvlchck.Core;

/// <summary>The code that .NET generates for reading the engine's own data files.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(GameFile))]
[JsonSerializable(typeof(InputFile))]
[JsonSerializable(typeof(RecordingFile))]
internal sealed partial class EngineJson : JsonSerializerContext;
