namespace Shvlchck.Engine.Tests;

public sealed class GameLoopTests
{
    private const int StepsPerSecond = 10;

    private readonly FakeClock clock = new();
    private readonly FakeLoopHost host;

    public GameLoopTests()
    {
        host = new FakeLoopHost(clock);
    }

    [Fact]
    public void EachFrameReadsInputThenStepsThenDraws()
    {
        host.PlanFrame(secondsSinceLastFrame: 0.2);

        RunLoop();

        Assert.Equal(["input", "step", "step", "draw", "input"], host.Calls);
    }

    [Fact]
    public void ClosingEndsTheLoopWithoutAnotherStepOrPicture()
    {
        RunLoop();

        Assert.Equal(["input"], host.Calls);
    }

    [Fact]
    public void AFastDisplayDrawsBetweenStepsAndBlends()
    {
        for (int frame = 0; frame < 4; frame++)
        {
            host.PlanFrame(secondsSinceLastFrame: 0.025);
        }

        RunLoop();

        Assert.Single(host.Steps);
        Assert.Equal([0.25f, 0.5f, 0.75f, 0f], host.Blends);
    }

    [Fact]
    public void StepsAreNumberedInOrderAcrossFrames()
    {
        host.PlanFrame(secondsSinceLastFrame: 0.2);
        host.PlanFrame(secondsSinceLastFrame: 0.1);

        RunLoop();

        Assert.Equal([0L, 1L, 2L], host.Steps.Select(step => step.StepNumber));
        Assert.All(host.Steps, step => Assert.Equal(StepsPerSecond, step.StepsPerSecond));
    }

    [Fact]
    public void AStallRunsFiveStepsThenCarriesOnNormally()
    {
        host.PlanFrame(secondsSinceLastFrame: 60);
        host.PlanFrame(secondsSinceLastFrame: 0.1);

        RunLoop();

        Assert.Equal(["input", "step", "step", "step", "step", "step", "draw", "input", "step", "draw", "input"], host.Calls);
        Assert.Equal(5, host.Steps[^1].StepNumber);
    }

    [Fact]
    public void AMinimizedGameRestsAndDoesNotCatchUpAfterwards()
    {
        host.PlanFrame(secondsSinceLastFrame: 0.1);
        host.PlanFrame(secondsSinceLastFrame: 30, isMinimized: true);
        host.PlanFrame(secondsSinceLastFrame: 30, isMinimized: true);
        host.PlanFrame(secondsSinceLastFrame: 0.1);

        RunLoop();

        Assert.Equal(
            ["input", "step", "draw", "input", "wait", "input", "wait", "input", "step", "draw", "input"],
            host.Calls);
    }

    [Fact]
    public void TimeSpentOpeningTheWindowDoesNotBecomeSteps()
    {
        GameLoop loop = new(host, clock, StepsPerSecond);
        clock.AdvanceSeconds(3);
        host.PlanFrame(secondsSinceLastFrame: 0);

        loop.Run();

        Assert.Empty(host.Steps);
    }

    private void RunLoop()
    {
        new GameLoop(host, clock, StepsPerSecond).Run();
    }
}
