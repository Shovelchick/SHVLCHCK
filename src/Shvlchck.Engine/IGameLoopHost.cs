using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>What the game loop controls. Tests replace the window with a fake one.</summary>
internal interface IGameLoopHost
{
    /// <summary>True when the loop should end. The loop looks at it after <see cref="ReadInput"/>.</summary>
    bool IsCloseRequested { get; }

    /// <summary>True when there is nothing to see, so the game should rest.</summary>
    bool IsMinimized { get; }

    void ReadInput();

    /// <summary>Blocks for a short time, or until something happens to the window.</summary>
    void WaitWhileMinimized();

    void RunStep(StepTime time);

    /// <summary>Draws and shows one picture.</summary>
    void DrawFrame(float blend);
}
