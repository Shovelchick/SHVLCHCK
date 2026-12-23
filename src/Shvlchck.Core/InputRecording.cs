using System.Numerics;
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
            return new InputRecording(file);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"Could not read the recording '{path}'. {exception.Message} Check the path, then try again.",
                exception);
        }
    }

    /// <summary>Writes the recording to a JSON file, and makes its folder if needed. A file that is already there is replaced.</summary>
    /// <param name="path">The path of the file.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file cannot be written.
    /// </exception>
    public void Save(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            File.WriteAllBytes(path, RecordingFile.Format.Write(file));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"Could not write the recording '{path}'. {exception.Message} Choose another path, or close the program that uses it.",
                exception);
        }
    }

    /// <summary>Gives the input of every step in order. Tests can use this to play a game without a window.</summary>
    /// <returns>The input of each step. It is the same object each time, so do not keep it.</returns>
    public IEnumerable<InputState> Play()
    {
        InputState input = new(file.Actions);
        float[] strengths = new float[file.Actions.Count];
        Vector2? pointer = null;
        ScreenSize screen = input.ScreenSize;
        int nextChange = 0;

        for (int step = 0; step < file.StepCount; step++)
        {
            while (nextChange < file.Changes.Count && file.Changes[nextChange].Step == step)
            {
                RecordedChange change = file.Changes[nextChange];
                ApplyStrengths(change, strengths);
                pointer = change.Pointer is RecordedPointer place ? new Vector2(place.X, place.Y) : pointer;
                screen = change.Screen is WindowSize size ? new ScreenSize(size.Width, size.Height) : screen;
                nextChange++;
            }

            input.Advance(strengths, pointer, screen);
            yield return input;
        }
    }

    private void ApplyStrengths(RecordedChange change, float[] strengths)
    {
        if (change.Strengths is null)
        {
            return;
        }

        for (int index = 0; index < strengths.Length; index++)
        {
            strengths[index] = change.Strengths.GetValueOrDefault(file.Actions[index], strengths[index]);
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
