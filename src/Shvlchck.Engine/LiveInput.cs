using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Turns the player's keyboard, mouse and gamepads into the game's actions.</summary>
internal sealed class LiveInput : IStepInput
{
    private readonly PlatformWindow window;
    private readonly InputState state;
    private readonly InputControl[][] controlsByAction;
    private readonly float[] strengths;

    public LiveInput(PlatformWindow window, InputFile? file)
    {
        this.window = window;
        controlsByAction = file is null ? [] : [.. file.Actions.Values.Select(controls => controls.ToArray())];
        strengths = new float[controlsByAction.Length];
        state = new InputState(file is null ? [] : file.Actions.Keys);
    }

    public bool IsFinished => false;

    public InputState Next()
    {
        for (int action = 0; action < controlsByAction.Length; action++)
        {
            strengths[action] = GetStrongest(controlsByAction[action]);
        }

        bool wasFocusLost = window.Input.HasLostFocus;
        IReadOnlyList<string> droppedPaths = window.Input.DroppedFiles;
        window.Input.EndStep();
        (int width, int height) = window.GetSizeInPixels();
        Vector2? pointer = window.GetPointerInPixels();
        ScreenSize screenSize = new(Math.Max(1, width), Math.Max(1, height));
        state.Advance(strengths, pointer, screenSize, wasFocusLost, CreateDroppedFiles(droppedPaths));
        return state;
    }

    /// <summary>Nearly always there are none, and then this makes no garbage.</summary>
    private static DroppedFile[]? CreateDroppedFiles(IReadOnlyList<string> paths)
    {
        return paths.Count == 0 ? null : [.. paths.Select(path => new DroppedFile(path))];
    }

    private float GetStrongest(InputControl[] controls)
    {
        float strongest = 0f;

        foreach (InputControl control in controls)
        {
            strongest = Math.Max(strongest, window.Input.GetStrength(control));
        }

        return strongest;
    }
}
