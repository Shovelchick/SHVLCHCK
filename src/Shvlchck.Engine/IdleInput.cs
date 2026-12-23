using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>A player who does nothing, for as long as needed.</summary>
internal sealed class IdleInput : IStepInput
{
    private readonly InputState state;
    private readonly float[] strengths;
    private readonly ScreenSize screenSize;

    public IdleInput(InputFile? file, ScreenSize screenSize)
    {
        this.screenSize = screenSize;
        state = new InputState(InputNames.GetActions(file));
        strengths = new float[state.ActionNames.Count];
    }

    public bool IsFinished => false;

    public InputState Next()
    {
        state.Advance(strengths, pointerPosition: null, screenSize);
        return state;
    }
}
