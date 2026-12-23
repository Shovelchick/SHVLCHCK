using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>Runs a game: read input, run the simulation steps that are due, then draw and show a picture.</summary>
internal sealed class GameLoop
{
    private readonly IGameLoopHost host;
    private readonly FixedStepTimer timer;
    private readonly int stepsPerSecond;
    private long nextStepNumber;

    public GameLoop(IGameLoopHost host, TimeProvider clock, int stepsPerSecond)
    {
        this.host = host;
        this.stepsPerSecond = stepsPerSecond;
        timer = new FixedStepTimer(clock, stepsPerSecond);
    }

    /// <summary>Runs until the host asks to close.</summary>
    public void Run()
    {
        // Opening the window took time that the game should not try to catch up on.
        timer.SkipElapsedTime();

        while (true)
        {
            host.ReadInput();

            if (host.IsCloseRequested)
            {
                return;
            }

            if (host.IsMinimized)
            {
                Rest();
            }
            else
            {
                RunFrame();
            }
        }
    }

    private void RunFrame()
    {
        int dueSteps = timer.TakeDueSteps();

        for (int step = 0; step < dueSteps; step++)
        {
            host.RunStep(new StepTime(nextStepNumber, stepsPerSecond));
            nextStepNumber++;
        }

        host.DrawFrame(timer.Blend);
    }

    /// <summary>Pauses the game while it is minimized, so that it uses no power and does not play on unseen.</summary>
    private void Rest()
    {
        host.WaitWhileMinimized();
        timer.SkipElapsedTime();
    }
}
