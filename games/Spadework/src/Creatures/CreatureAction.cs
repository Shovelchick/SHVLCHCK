namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>What a creature does. The name in small letters is also the name of its animation.</summary>
internal enum CreatureAction
{
    /// <summary>It walks. The beetle does nothing else.</summary>
    Walk,

    /// <summary>It turns around where it is.</summary>
    Turn,

    /// <summary>It waits for its first hop.</summary>
    Sit,

    /// <summary>It is about to hop, so that the player can see it coming.</summary>
    Crouch,

    /// <summary>It is on the way up.</summary>
    Rise,

    /// <summary>It is on the way down.</summary>
    Fall,

    /// <summary>It came down, and waits for the next hop.</summary>
    Land,

    /// <summary>It flies.</summary>
    Fly,

    /// <summary>The hero jumped on it. It can do no harm now, and is gone after a moment.</summary>
    Squashed,
}
