using System.Text.Json.Serialization;

namespace Shvlchck.Menus;

/// <summary>The code that .NET generates for reading the engine's own files with settings.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(PlayerSettings))]
internal sealed partial class MenusJson : JsonSerializerContext;
