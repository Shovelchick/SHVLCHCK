using Shvlchck.Core;
using Shvlchck.Core.Input;

namespace Shvlchck.Engine;

/// <summary>Passes the input on, and writes it down on the way.</summary>
internal sealed class RecordingInput(IStepInput source, InputRecorder recorder) : IStepInput
{
    public bool IsFinished => source.IsFinished;

    public InputState Next()
    {
        InputState input = source.Next();
        recorder.Add(input);
        return input;
    }
}
