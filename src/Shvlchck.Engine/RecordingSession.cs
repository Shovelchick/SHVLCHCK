using Shvlchck.Core;
using Shvlchck.Core.Input;

namespace Shvlchck.Engine;

/// <summary>Saves what is recorded when a game ends, and keeps an older recording when the game never started.</summary>
/// <param name="path">The path of the recording.</param>
/// <param name="errors">Where to say that a recording could not be saved after the game itself had failed.</param>
internal sealed class RecordingSession(string path, TextWriter errors)
{
    /// <summary>Runs the game and saves the recording, also when an error ends the game after at least one step.</summary>
    /// <param name="recorder">What the game writes its steps to.</param>
    /// <param name="playGame">Creates and runs the game, until the player closes it.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the recording cannot be written. A path that does not work is noticed before the game is created.
    /// </exception>
    public void Run(InputRecorder recorder, Action playGame)
    {
        // Nobody should play for an hour before noticing this.
        InputRecording.ThrowIfNotWritable(path);

        try
        {
            playGame();
        }
        catch
        {
            SaveAfterError(recorder.Finish());
            throw;
        }

        recorder.Finish().Save(path);
    }

    /// <summary>The game's own error is the important one, so a second one here must not take its place.</summary>
    private void SaveAfterError(InputRecording recording)
    {
        if (recording.StepCount == 0)
        {
            // The game never started, so there is nothing to keep that could be worth more than an older recording.
            return;
        }

        try
        {
            recording.Save(path);
        }
        catch (ShvlchckException exception)
        {
            errors.WriteLine(exception.Message);
        }
    }
}
