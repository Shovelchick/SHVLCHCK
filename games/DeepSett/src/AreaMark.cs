using System.Collections.Frozen;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett;

/// <summary>
/// The marks of tiles that the code knows. All others only choose a picture, and are named in the files in <c>world/</c> and, for
/// villagers, in <c>look.json</c>.
/// </summary>
internal static class AreaMark
{
    /// <summary>Where the hero stands at first.</summary>
    public const string Start = "start";

    /// <summary>Something flat that nobody can walk on. Whatever flies goes over it, and everybody sees past it.</summary>
    public const string Water = "water";

    /// <summary>Ground that a shovel can dig in.</summary>
    public const string SoftGround = "soft-ground";

    /// <summary>Another tile of a thing that covers several, such as a house. The thing's own mark is on its lower left tile.</summary>
    public const string Covered = "covered";

    /// <summary>Where the honeyguide sits.</summary>
    public const string Honeyguide = "honeyguide";

    /// <summary>Gets the marks of the tiles where an enemy lives.</summary>
    public static FrozenDictionary<string, EnemyKind> Enemies { get; } = new Dictionary<string, EnemyKind>
    {
        ["rat"] = EnemyKind.Rat,
        ["boar"] = EnemyKind.Boar,
        ["toad"] = EnemyKind.Toad,
    }.ToFrozenDictionary();
}
