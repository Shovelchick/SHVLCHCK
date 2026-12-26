using System.Text.Json.Serialization;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The code that .NET generates for reading the files of the art program. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(BackgroundFile))]
[JsonSerializable(typeof(ColorsFile))]
[JsonSerializable(typeof(DecorationsFile))]
[JsonSerializable(typeof(FigureFile))]
[JsonSerializable(typeof(PuppetFile))]
[JsonSerializable(typeof(MotionFile))]
[JsonSerializable(typeof(TilesArtFile))]
[JsonSerializable(typeof(WorldColorsFile))]
internal sealed partial class ArtJson : JsonSerializerContext;
