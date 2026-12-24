using System.Text.Json.Serialization;
using Shvlchck.Games.MarbleRun.Cameras;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The code that .NET generates for reading the game's files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(BestTimesFile))]
[JsonSerializable(typeof(CourseFile))]
[JsonSerializable(typeof(EffectsFile))]
[JsonSerializable(typeof(FeelFile))]
[JsonSerializable(typeof(FollowCameraSettings))]
[JsonSerializable(typeof(HudFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(MenusFile))]
[JsonSerializable(typeof(RulesFile))]
[JsonSerializable(typeof(SoundsFile))]
internal sealed partial class MarbleRunJson : JsonSerializerContext;
