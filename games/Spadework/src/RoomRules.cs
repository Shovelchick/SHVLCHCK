using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework;

/// <summary>How everything in a level works, apart from the level itself.</summary>
/// <param name="Feel">How the hero moves.</param>
/// <param name="Play">Digging, being hurt and touching things.</param>
/// <param name="Creatures">How the creatures move.</param>
internal sealed record RoomRules(CharacterFeel Feel, PlayRules Play, CreatureRules Creatures);
