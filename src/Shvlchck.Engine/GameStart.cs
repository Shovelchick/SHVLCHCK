using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>What a new game starts with. <see cref="GameRunner.Run"/> gives it to the code that creates the game.</summary>
public sealed class GameStart
{
    internal GameStart(GameData data, PlayerFiles playerFiles, RandomNumbers random, bool isExported)
    {
        Data = data;
        PlayerFiles = playerFiles;
        Random = random;
        IsExported = isExported;
    }

    /// <summary>Gets the game's data files.</summary>
    public GameData Data { get; }

    /// <summary>Gets the player's settings, high scores and saves.</summary>
    /// <remarks>
    /// When a game is recorded, played back or run without a window, there are no files at first, and new ones are forgotten at
    /// the end. The game then repeats exactly, and the player's real files stay as they are.
    /// </remarks>
    public PlayerFiles PlayerFiles { get; }

    /// <summary>Gets the random numbers for the game's rules. They are different each time someone plays.</summary>
    public RandomNumbers Random { get; }

    /// <summary>Gets whether this is the exported game that players have, and not the one that is still being made.</summary>
    /// <remarks>
    /// Use it to turn off what only helps while making the game, such as a key that reads the data files again. The data of an
    /// exported game is inside the program and never changes.
    /// </remarks>
    public bool IsExported { get; }
}
