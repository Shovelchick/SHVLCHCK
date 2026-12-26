using System.Numerics;
using Shvlchck.Core.Data;
using Shvlchck.Core.Input;

namespace Shvlchck.Core;

/// <summary>What a player did in a game, step by step. Playing it back gives the same game again.</summary>
/// <remarks>
/// It holds the actions and not the keys, so it still works after <c>input.json</c> connects them to other keys.<br/>
/// The result is the same only with the same program and the same data files.
/// </remarks>
public sealed class InputRecording
{
    private readonly RecordingFile file;

    internal InputRecording(RecordingFile file)
    {
        this.file = file;
    }

    /// <summary>Gets how many simulation steps the recording has.</summary>
    public int StepCount => file.StepCount;

    /// <summary>Gets how many simulation steps made one second of game time.</summary>
    public int StepsPerSecond => file.StepsPerSecond;

    /// <summary>Gets the seed that the game's random numbers started with. A game must start with it to be the same again.</summary>
    public int Seed => file.Seed ?? 0;

    /// <summary>Reads a recording.</summary>
    /// <param name="path">The path of the file.</param>
    /// <returns>The recording.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file does not exist, cannot be opened or has mistakes. The message lists all of them.
    /// </exception>
    public static InputRecording Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        try
        {
            RecordingFile file = RecordingFile.Format.Read(
                File.ReadAllBytes(path), path, otherFiles: null, InputErrorCodes.RecordingFailed);
            ThrowIfOutOfOrder(file, path);
            return new InputRecording(FindDroppedFiles(file, path));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"Could not read the recording '{path}'. {exception.Message} Check the path, then try again.",
                exception);
        }
    }

    /// <summary>
    /// Writes the recording to a JSON file, and makes its folder if needed. A file that is already there is replaced only when the
    /// new one is complete.
    /// </summary>
    /// <param name="path">The path of the file.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file cannot be written. A file that was already there is still as it was.
    /// </exception>
    internal void Save(string path)
    {
        byte[] contents = RecordingFile.Format.Write(file);
        UseFile(path, fullPath => FileReplacement.Write(fullPath, contents));
    }

    /// <summary>Finds out whether a recording can be saved there, and makes the folder if needed. A file that is there does not change.</summary>
    /// <param name="path">The path of the file.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file could not be written.
    /// </exception>
    internal static void ThrowIfNotWritable(string path)
    {
        UseFile(path, FileReplacement.ThrowIfImpossible);
    }

    /// <summary>Makes the folder of the file, and explains what goes wrong with either.</summary>
    private static void UseFile(string path, Action<string> use)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        try
        {
            string fullPath = Path.GetFullPath(path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            use(fullPath);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"Could not write the recording '{path}'. {exception.Message} Choose another path, or close the program that uses it.",
                exception);
        }
    }

    /// <summary>Makes a recording of only the first steps. One that is shorter already stays as it is.</summary>
    internal InputRecording TakeFirst(int stepCount)
    {
        return stepCount >= file.StepCount
            ? this
            : new InputRecording(file with
            {
                StepCount = stepCount,
                Changes = [.. file.Changes.TakeWhile(change => change.Step < stepCount)],
            });
    }

    /// <summary>Gives the input of every step in order, for a game that has exactly the recorded actions.</summary>
    internal IEnumerable<InputState> Play()
    {
        return Play(new InputState(file.Actions));
    }

    /// <summary>Gives the input of every step in order.</summary>
    /// <param name="input">
    /// The input of the game, with all of its actions. An action that the recording does not have is never done.
    /// </param>
    /// <returns>The same object each time, moved on by one step.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the recording has an action that the game does not have.
    /// </exception>
    internal IEnumerable<InputState> Play(InputState input)
    {
        ThrowIfActionIsMissing(input.ActionNames);
        return PlaySteps(input);
    }

    private IEnumerable<InputState> PlaySteps(InputState input)
    {
        float[] strengths = new float[input.ActionNames.Count];
        Vector2? pointer = input.MousePosition;
        ScreenSize screen = input.ScreenSize;
        int nextChange = 0;

        for (int step = 0; step < file.StepCount; step++)
        {
            bool wasFocusLost = false;
            DroppedFile[]? droppedFiles = null;

            while (nextChange < file.Changes.Count && file.Changes[nextChange].Step == step)
            {
                RecordedChange change = file.Changes[nextChange];
                ApplyStrengths(change, input.ActionNames, strengths);
                pointer = change.Pointer is RecordedPointer place ? new Vector2(place.X, place.Y) : pointer;
                screen = change.Screen is WindowSize size ? screen with { Width = size.Width, Height = size.Height } : screen;
                wasFocusLost = change.FocusLost ?? false;
                droppedFiles = change.DroppedFiles is null ? null : [.. change.DroppedFiles.Select(path => new DroppedFile(path))];
                nextChange++;
            }

            input.Advance(strengths, pointer, screen, wasFocusLost, droppedFiles);
            yield return input;
        }
    }

    private static void ApplyStrengths(RecordedChange change, IReadOnlyList<string> actions, float[] strengths)
    {
        if (change.Strengths is null)
        {
            return;
        }

        for (int index = 0; index < strengths.Length; index++)
        {
            strengths[index] = change.Strengths.GetValueOrDefault(actions[index], strengths[index]);
        }
    }

    private void ThrowIfActionIsMissing(IReadOnlyList<string> actionNames)
    {
        string? missing = file.Actions.FirstOrDefault(action => !actionNames.Contains(action));

        if (missing is not null)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"The recording has the action '{missing}', which the game does not have. The game's actions are: "
                    + $"{string.Join(", ", actionNames)}. Correct the name in the recording or in {InputFile.FileName}.");
        }
    }

    /// <summary>Checks what the format of the file cannot express.</summary>
    private static void ThrowIfOutOfOrder(RecordingFile file, string path)
    {
        int lastStep = -1;

        foreach ((int index, RecordedChange change) in file.Changes.Index())
        {
            string? mistake = FindMistake(file, change, lastStep);

            if (mistake is not null)
            {
                throw new ShvlchckException(InputErrorCodes.RecordingFailed, $"{path}: 'changes[{index}]' {mistake}");
            }

            lastStep = change.Step;
        }

        if (file.Actions.Distinct(StringComparer.Ordinal).Count() != file.Actions.Count)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed, $"{path}: 'actions' has the same name twice. Remove one of them.");
        }
    }

    /// <summary>Gives every dropped file its whole path.</summary>
    private static RecordingFile FindDroppedFiles(RecordingFile file, string path)
    {
        return file with { Changes = [.. file.Changes.Select((change, index) => FindDroppedFiles(change, index, path))] };
    }

    private static RecordedChange FindDroppedFiles(RecordedChange change, int index, string path)
    {
        if (change.DroppedFiles is null)
        {
            return change;
        }

        List<string> wholePaths = [];

        foreach (string droppedPath in change.DroppedFiles)
        {
            (string wholePath, string? mistake) = DroppedPaths.Find(droppedPath, DroppedPaths.FindFolder(path));

            if (mistake is not null)
            {
                throw new ShvlchckException(InputErrorCodes.RecordingFailed, $"{path}: 'changes[{index}].droppedFiles': {mistake}");
            }

            wholePaths.Add(wholePath);
        }

        return change with { DroppedFiles = wholePaths };
    }

    private static string? FindMistake(RecordingFile file, RecordedChange change, int lastStep)
    {
        if (change.Step <= lastStep)
        {
            return $"is for step {change.Step}, but the change before it is for step {lastStep}. Each step must be higher than the last.";
        }

        if (change.Step >= file.StepCount)
        {
            return $"is for step {change.Step}, but the recording ends after step {file.StepCount - 1}. Raise 'stepCount' or remove the change.";
        }

        string? unknownAction = change.Strengths?.Keys.FirstOrDefault(name => !file.Actions.Contains(name));
        return unknownAction is null
            ? null
            : $"uses the action '{unknownAction}', which is not in 'actions'. Add it there, or correct the name.";
    }
}
