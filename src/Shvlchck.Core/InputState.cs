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

    /// <param name="actionNames">The names of the game's actions.</param>
    /// <param name="screenSize">The size of the picture before the first step, or null when it does not matter.</param>
    internal InputState(IEnumerable<string> actionNames, ScreenSize? screenSize = null)
    {
        ScreenSize = screenSize ?? new ScreenSize(1, 1);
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
    public Vector2? MousePosition { get; private set; }

    /// <summary>Gets whether the mouse moved since the step before.</summary>
    public bool HasMouseMoved { get; private set; }

    /// <summary>Gets the size of the picture during this step.</summary>
    /// <remarks>Rules must use this one and not the size of the frame, so that a recording gives the same result again.</remarks>
    public ScreenSize ScreenSize { get; private set; }

    /// <summary>Gets whether the window lost the focus since the step before, such as when the player switched to another window.</summary>
    /// <remarks>
    /// It is true in only one step. A game that can be paused should pause then, and go on only when the player asks for it.<br/>
    /// A recording keeps it, so that the game pauses at the same step again.
    /// </remarks>
    public bool WasFocusLost { get; private set; }

    /// <summary>
    /// Gets the files that the player dragged onto the window since the step before, in the order that the system gave them. It is
    /// nearly always empty.
    /// </summary>
    /// <remarks>
    /// Each file is here in only one step. A folder counts as a file, but cannot be read.<br/>
    /// A recording keeps only the paths, so it gives the same game again as long as the files are still there and unchanged.
    /// </remarks>
    public IReadOnlyList<DroppedFile> DroppedFiles { get; private set; } = [];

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
    /// <param name="mousePosition">Where the mouse is.</param>
    /// <param name="screenSize">The size of the picture.</param>
    /// <param name="wasFocusLost">Whether the window lost the focus since the step before.</param>
    /// <param name="droppedFiles">The files that were dragged onto the window since the step before, or null for none.</param>
    internal void Advance(
        ReadOnlySpan<float> newStrengths,
        Vector2? mousePosition,
        ScreenSize screenSize,
        bool wasFocusLost = false,
        IReadOnlyList<DroppedFile>? droppedFiles = null)
    {
        DroppedFiles = droppedFiles ?? [];
        WasFocusLost = wasFocusLost;
        (previousStrengths, strengths) = (strengths, previousStrengths);
        newStrengths.CopyTo(strengths);
        HasMouseMoved = MousePosition is not null && mousePosition != MousePosition;
        MousePosition = mousePosition;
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
            : $"Add it to {InputFile.FileName} in the game's data folder, or correct the name in the code. {DescribeActions()}";
        return new ShvlchckException(InputErrorCodes.UnknownAction, $"There is no action named '{action}'. {advice}");
    }

    private string DescribeActions()
    {
        return actionNames.Length == 0
            ? "The game has no actions yet."
            : $"The game's actions are: {string.Join(", ", actionNames)}.";
    }
}
