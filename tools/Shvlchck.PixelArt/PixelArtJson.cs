using System.Text.Json.Serialization;

namespace Shvlchck.PixelArt;

/// <summary>The code that .NET generates for reading the files that all art programs share.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ColorsFile))]
internal sealed partial class PixelArtJson : JsonSerializerContext;
