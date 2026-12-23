using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>Plays a recording instead of listening to the player.</summary>
/// <param name="recording">What the player did.</param>
/// <param name="input">The input of the game, with all of its actions.</param>
internal sealed class RecordedInput(InputRecording recording, InputState input) : IStepInput
{
    private readonly IEnumerator<InputState> steps = recording.Play(input).GetEnumerator();
    private int stepsLeft = recording.StepCount;

    public bool IsFinished => stepsLeft == 0;

    public InputState Next()
    {
        if (!steps.MoveNext())
        {
            throw new InvalidOperationException("The recording has no more steps.");
        }

        stepsLeft--;
        return steps.Current;
    }
}
