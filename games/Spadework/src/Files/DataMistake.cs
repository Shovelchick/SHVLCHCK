using Shvlchck.Core;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>Reports a mistake in a data file that no schema can express, so the check command cannot find it.</summary>
internal static class DataMistake
{
    /// <summary>Errors in the game's data start with this, the way the engine's errors start with a code.</summary>
    public const string ErrorCode = "SPADEWORK1";

    /// <summary>Makes the exception for a mistake.</summary>
    /// <param name="fileName">The file to correct.</param>
    /// <param name="message">What is wrong and how to correct it.</param>
    public static ShvlchckException In(string fileName, string message)
    {
        return new ShvlchckException(ErrorCode, $"{fileName}: {message}");
    }

    /// <summary>Makes the exception for the mistakes in a map, with the line and the column of each one.</summary>
    /// <param name="fileName">The file to correct.</param>
    /// <param name="mistakes">The mistakes.</param>
    public static ShvlchckException In(string fileName, IEnumerable<MapMistake> mistakes)
    {
        IEnumerable<string> lines = mistakes.Select(
            mistake => $"{fileName}, line {mistake.Place.Line}, column {mistake.Place.Column}: {mistake.Message}");
        return new ShvlchckException(ErrorCode, string.Join(Environment.NewLine, lines));
    }
}
