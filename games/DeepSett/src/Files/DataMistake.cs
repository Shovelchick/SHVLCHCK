using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Reports mistakes in a data file that no schema can express, so the check command cannot find them.</summary>
internal static class DataMistake
{
    /// <summary>Errors in the game's data start with this, the way the engine's errors start with a code.</summary>
    public const string ErrorCode = "DEEPSETT1";

    /// <summary>Makes the exception for the mistakes in a file.</summary>
    /// <param name="fileName">The file to correct.</param>
    /// <param name="messages">What is wrong and how to correct it.</param>
    public static ShvlchckException In(string fileName, params IEnumerable<string> messages)
    {
        return new ShvlchckException(
            ErrorCode, string.Join(Environment.NewLine, messages.Select(message => $"{fileName}: {message}")));
    }
}
