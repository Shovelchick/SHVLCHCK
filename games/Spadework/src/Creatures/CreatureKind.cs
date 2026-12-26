using System.Numerics;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>The kinds of creatures. The name in small letters is also the mark that puts one into a level.</summary>
internal enum CreatureKind
{
    /// <summary>It walks to and fro on its ground.</summary>
    Beetle,

    /// <summary>It sits for a while, and then hops.</summary>
    Frog,

    /// <summary>It flies to and fro and up and down.</summary>
    Bee,
}

/// <summary>Where a creature is when the level begins.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Feet">The middle of its lower side, in tiles.</param>
internal readonly record struct CreaturePlace(CreatureKind Kind, Vector2 Feet);
