using System.Text.Json.Serialization;

namespace Shvlchck.Animation;

/// <summary>The code that .NET generates for reading animations.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AnimationSheetEntry))]
internal sealed partial class AnimationJson : JsonSerializerContext;
