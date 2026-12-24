using Shvlchck.Core;

namespace Shvlchck.Engine.Tests;

/// <summary>Stands in for the window. It plays one planned frame per call to ReadInput, then asks to close.</summary>
internal sealed class FakeLoopHost(FakeClock clock) : IGameLoopHost
{
    private readonly Queue<PlannedFrame> plannedFrames = new();

    /// <summary>What the loop did, in order.</summary>
    public List<string> Calls { get; } = [];

    public List<StepTime> Steps { get; } = [];

    public List<float> Blends { get; } = [];

    public bool IsCloseRequested { get; private set; }

    public bool IsMinimized { get; private set; }

    public void PlanFrame(double secondsSinceLastFrame, bool isMinimized = false)
    {
        plannedFrames.Enqueue(new PlannedFrame(secondsSinceLastFrame, isMinimized));
    }

    public void ReadInput()
    {
        Calls.Add("input");

        if (!plannedFrames.TryDequeue(out PlannedFrame? frame))
        {
            IsCloseRequested = true;
            return;
        }

        IsMinimized = frame.IsMinimized;
        clock.AdvanceSeconds(frame.SecondsSinceLastFrame);
    }

    public void WaitWhileMinimized()
    {
        Calls.Add("wait");
    }

    public void RunStep(StepTime time)
    {
        Calls.Add("step");
        Steps.Add(time);
    }

    public void DrawFrame(float blend)
    {
        Calls.Add("draw");
        Blends.Add(blend);
    }

    private sealed record PlannedFrame(double SecondsSinceLastFrame, bool IsMinimized);
}
