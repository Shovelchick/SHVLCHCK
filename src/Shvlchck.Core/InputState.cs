using System.Numerics;
using Shvlchck.Core.Data;
using Shvlchck.Core.Input;

namespace Shvlchck.Core;

/// <summary>What the player does during one simulation step.</summary>
/// <remarks>
/// A game asks for its own actions, such as "move-left", and never for keys or buttons. <c>input.json</c> connects the two.<br/>
/// The engine reuses this object for every step, so do not keep it after the update method returns.
/// </remarks>
public sealed class InputState
{
    /// <summary>How far a stick or trigger must be moved before it counts as pressed.</summary>
    private const float PressedStrength = 0.5f;

    private readonly string[] actionNames;
    private readonly Dictionary<string, int> indexesByName;
    private float[] strengths;
    private float[] previousStrengths;

    internal InputState(IEnumerable<string> actionNames)
    {
        this.actionNames = [.. actionNames];
        indexesByName = this.actionNames.Index().ToDictionary(action => action.Item, action => action.Index, StringComparer.Ordinal);
        strengths = new float[this.actionNames.Length];
        previousStrengths = new float[this.actionNames.Length];
    }

    /// <summary>Gets where the mouse is, or null when it has not been over the window yet.</summary>
    /// <remarks>
    /// It is the distance in pixels from the top left corner of the picture. Give it to the camera's <c>ScreenToWorld</c>
    /// method, together with <see cref="ScreenSize"/>, to find the place in the world.
    /// </remarks>
    public Vector2? PointerPosition { get; private set; }

    /// <summary>Gets whether the mouse moved since the step before.</summary>
    public bool HasPointerMoved { get; private set; }

    /// <summary>Gets the size of the picture during this step.</summary>
    /// <remarks>Rules must use this one and not the size of the frame, so that a recording gives the same result again.</remarks>
    public ScreenSize ScreenSize { get; private set; } = new(1, 1);

    internal IReadOnlyList<string> ActionNames => actionNames;

    internal ReadOnlySpan<float> Strengths => strengths;

    /// <summary>Says whether the player is doing an action, such as holding its key down.</summary>
    /// <param name="action">The name of the action in <c>input.json</c>.</param>
    /// <returns>True when a key or button is down, or a stick or trigger is moved at least halfway.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when there is no action with this name.
    /// </exception>
    public bool IsDown(string action)
    {
        return strengths[FindIndex(action)] >= PressedStrength;
    }

    /// <summary>Says whether the player started an action in this step. Holding a key down counts once.</summary>
    /// <param name="action">The name of the action in <c>input.json</c>.</param>
    /// <returns>True in the first step of each press.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when there is no action with this name.
    /// </exception>
    public bool WasPressed(string action)
    {
        int index = FindIndex(action);
        return strengths[index] >= PressedStrength && previousStrengths[index] < PressedStrength;
    }

    /// <summary>Says how strongly the player does an action, for movement that a stick can control.</summary>
    /// <param name="action">The name of the action in <c>input.json</c>.</param>
    /// <returns>0 for not at all, up to 1 for fully. A key or button is always one or the other.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when there is no action with this name.
    /// </exception>
    public float GetStrength(string action)
    {
        return strengths[FindIndex(action)];
    }

    /// <summary>Moves on to the next step.</summary>
    /// <param name="newStrengths">One strength for each action, in the order of <see cref="ActionNames"/>.</param>
    /// <param name="pointerPosition">Where the mouse is.</param>
    /// <param name="screenSize">The size of the picture.</param>
    internal void Advance(ReadOnlySpan<float> newStrengths, Vector2? pointerPosition, ScreenSize screenSize)
    {
        (previousStrengths, strengths) = (strengths, previousStrengths);
        newStrengths.CopyTo(strengths);
        HasPointerMoved = PointerPosition is not null && pointerPosition != PointerPosition;
        PointerPosition = pointerPosition;
        ScreenSize = screenSize;
    }

    private int FindIndex(string action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return indexesByName.TryGetValue(action, out int index) ? index : throw CreateUnknownActionError(action);
    }

    private ShvlchckException CreateUnknownActionError(string action)
    {
        string advice = CloseName.Find(action, actionNames) is string closeName
            ? $"Did you mean '{closeName}'?"
            : $"Add it to {InputFile.FileName} in the game's data folder, and start the game with GameSettings.From(data). "
                + "A recording has the actions from when it was made, so record it again after adding one.";
        return new ShvlchckException(InputErrorCodes.UnknownAction, $"There is no action named '{action}'. {advice}");
    }
}
