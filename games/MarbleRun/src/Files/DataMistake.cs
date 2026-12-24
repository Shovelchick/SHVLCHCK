using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>Reports a mistake in a data file that no schema can express, so the check command cannot find it.</summary>
internal static class DataMistake
{
    /// <summary>Errors in the game's data start with this, the way the engine's errors start with a code.</summary>
    public const string ErrorCode = "MARBLERUN1";

    /// <summary>Makes the exception for a mistake.</summary>
    /// <param name="fileName">The file to correct.</param>
    /// <param name="message">What is wrong and how to correct it.</param>
    public static ShvlchckException In(string fileName, string message)
    {
        return new ShvlchckException(ErrorCode, $"{fileName}: {message}");
    }
}
