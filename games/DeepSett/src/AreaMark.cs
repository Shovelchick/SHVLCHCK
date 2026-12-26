using System.Collections.Frozen;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett;

/// <summary>The marks of tiles that the rules know. All others only choose a picture, and are named in <c>look.json</c>.</summary>
internal static class AreaMark
{
    /// <summary>Where the hero stands at first.</summary>
    public const string Start = "start";

    /// <summary>Something flat that nobody can walk on. Whatever flies goes over it, and everybody sees past it.</summary>
    public const string Water = "water";

    /// <summary>Gets the marks of the tiles where an enemy lives.</summary>
    public static FrozenDictionary<string, EnemyKind> Enemies { get; } = new Dictionary<string, EnemyKind>
    {
        ["rat"] = EnemyKind.Rat,
        ["boar"] = EnemyKind.Boar,
        ["toad"] = EnemyKind.Toad,
    }.ToFrozenDictionary();
}
