using System.Text.Json.Serialization;

namespace Shvlchck.Games.DeepSett.Art.Files;

/// <summary>The code that .NET generates for reading the files of the art program. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(FigureFile))]
[JsonSerializable(typeof(GroundsFile))]
[JsonSerializable(typeof(PuppetFile))]
[JsonSerializable(typeof(MotionFile))]
[JsonSerializable(typeof(ThingsFile))]
internal sealed partial class ArtJson : JsonSerializerContext;
