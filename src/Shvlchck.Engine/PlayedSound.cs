namespace Shvlchck.Engine;

/// <summary>A sound that a game started while it ran without a window. <see cref="HeadlessGame{TGame}.PlayedSounds"/> lists them.</summary>
/// <param name="Step">
/// The step in which it started, where 1 is the first one. It is the same count as <see cref="HeadlessGame{TGame}.StepCount"/>
/// has after that step. 0 means that it started while the game was loading.
/// </param>
/// <param name="File">The name of the file, such as "sounds/hit.wav" or "songs/castle.song".</param>
/// <param name="IsMusic">True for music, and false for an effect.</param>
/// <param name="Volume">
/// The volume that the game asked for, from 0 to 1. The volumes of all effects and of all music, which the player can change,
/// are not in it.
/// </param>
/// <param name="Pan">Where it is, from -1 for only left to 1 for only right. Music is always at 0.</param>
/// <param name="Pitch">How fast and high it is played, where 1 is as in the file. Music always has 1.</param>
public sealed record PlayedSound(long Step, string File, bool IsMusic, float Volume, float Pan, float Pitch)
{
    /// <summary>
    /// Gets whether it is an effect that goes on until it is stopped. Its volume, side and pitch here are the ones at the start.
    /// </summary>
    public bool IsLoop { get; init; }

    /// <summary>
    /// Gets the step in which the game stopped it, or null when it still plays. An effect that plays once always has null.
    /// </summary>
    public long? StoppedStep { get; init; }
}
