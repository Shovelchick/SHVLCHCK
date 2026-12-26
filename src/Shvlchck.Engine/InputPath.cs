using Shvlchck.Core;
using Shvlchck.Core.Input;

namespace Shvlchck.Engine;

/// <summary>Reads what a player does from a file, which is either a recording or a script.</summary>
internal static class InputPath
{
    private const string RecordingExtension = ".json";
    private const string ScriptExtension = ".txt";

    /// <param name="path">The path of the file.</param>
    /// <param name="settings">The settings of the game.</param>
    /// <param name="seed">The seed for a script, or null when it can be any. A recording has its own.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file cannot be read, has mistakes or does not fit to the game.
    /// </exception>
    public static InputRecording Load(string path, GameSettings settings, int? seed)
    {
        InputRecording recording = Path.GetExtension(path).ToLowerInvariant() switch
        {
            RecordingExtension => LoadRecording(path, seed),
            ScriptExtension => InputScript.Read(
                ReadText(path), path, settings.ActionNames, settings.StepsPerSecond, seed ?? GameRunner.DefaultSeed,
                DroppedPaths.FindFolder(path)),
            _ => throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"'{path}' is neither a recording nor a script. The name of a recording ends with {RecordingExtension}, and that "
                    + $"of a script with {ScriptExtension}."),
        };

        ThrowIfOtherSpeed(settings, recording);
        return recording;
    }

    public static void ThrowIfOtherSpeed(GameSettings settings, InputRecording recording)
    {
        if (settings.StepsPerSecond != recording.StepsPerSecond)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"The recording was made with {recording.StepsPerSecond} steps per second, but the game now runs with "
                    + $"{settings.StepsPerSecond}, so it would not be the same game. Change stepsPerSecond back, or record it again.");
        }
    }

    private static InputRecording LoadRecording(string path, int? seed)
    {
        InputRecording recording = InputRecording.Load(path);

        return seed is null || seed == recording.Seed
            ? recording
            : throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"The recording '{path}' was made with the seed {recording.Seed}, so it would not be the same game with {seed}. "
                    + "Leave out --seed.");
    }

    private static string ReadText(string path)
    {
        try
        {
            return File.ReadAllText(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"Could not read the script '{path}'. {exception.Message} Check the path, then try again.",
                exception);
        }
    }
}
