namespace Shvlchck.Engine;

/// <summary>What a game returns to the shell. The commands in tools/Shvlchck.Cli use the same numbers.</summary>
internal static class GameExitCode
{
    public const int Success = 0;

    /// <summary>Something that the game needs is missing or wrong, such as a data file. The message says how to fix it.</summary>
    public const int Failed = 1;

    public const int WrongUsage = 2;

    /// <summary>The game's own code threw an error or never finished.</summary>
    public const int GameCrashed = 3;
}
