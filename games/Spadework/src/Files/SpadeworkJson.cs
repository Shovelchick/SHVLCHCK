using System.Text.Json.Serialization;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.Scrolling;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The code that .NET generates for reading the game's files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AnimationSheetEntry))]
[JsonSerializable(typeof(CharacterFeel))]
[JsonSerializable(typeof(CreatureRules))]
[JsonSerializable(typeof(EffectsFile))]
[JsonSerializable(typeof(HeroRules))]
[JsonSerializable(typeof(LevelFile))]
[JsonSerializable(typeof(LevelListFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(MenusFile))]
[JsonSerializable(typeof(MusicFile))]
[JsonSerializable(typeof(PlayRules))]
[JsonSerializable(typeof(ProgressFile))]
[JsonSerializable(typeof(ScrollingCameraSettings))]
[JsonSerializable(typeof(SoundsFile))]
[JsonSerializable(typeof(TilePicturesEntry))]
internal sealed partial class SpadeworkJson : JsonSerializerContext;
