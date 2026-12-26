using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The kinds of enemy. Their names are also the marks in an area that say where they live.</summary>
internal enum EnemyKind
{
    Rat,
    Boar,
    Toad,
}

/// <summary>What an enemy does.</summary>
internal enum EnemyState
{
    /// <summary>It stands and strolls around its home, and has not noticed the hero.</summary>
    AtHome,

    /// <summary>It lost the hero and goes home.</summary>
    GoingHome,

    /// <summary>It goes after the hero, or waits near her for the right moment.</summary>
    Following,

    /// <summary>It stands still and shows that it will attack.</summary>
    Warning,

    Attacking,

    /// <summary>It stands still after an attack.</summary>
    Resting,

    /// <summary>It can do nothing, after a hit or after it ran into a wall.</summary>
    Dazed,

    /// <summary>It is beaten, and still there for a moment.</summary>
    Beaten,
}

/// <summary>An enemy of an area.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Tile">The tile where it lives.</param>
internal readonly record struct EnemyHome(EnemyKind Kind, (int Column, int Row) Tile);
