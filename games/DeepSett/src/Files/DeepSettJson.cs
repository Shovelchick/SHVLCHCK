using System.Text.Json.Serialization;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The code that .NET generates for reading and writing the data files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AreaFile))]
[JsonSerializable(typeof(AreasFile))]
[JsonSerializable(typeof(EnemyRules))]
[JsonSerializable(typeof(FightRules))]
[JsonSerializable(typeof(GroundsFile))]
[JsonSerializable(typeof(HeroFile))]
[JsonSerializable(typeof(LevelCameraSettings))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(MenusFile))]
[JsonSerializable(typeof(ThingsFile))]
[JsonSerializable(typeof(WalkFeel))]
internal sealed partial class DeepSettJson : JsonSerializerContext;
