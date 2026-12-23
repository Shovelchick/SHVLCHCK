using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>Plays a recording instead of listening to the player.</summary>
internal sealed class RecordedInput : IStepInput
{
    private readonly IEnumerator<InputState> steps;
    private int stepsLeft;

    public RecordedInput(InputRecording recording)
    {
        steps = recording.Play().GetEnumerator();
        stepsLeft = recording.StepCount;
    }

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
