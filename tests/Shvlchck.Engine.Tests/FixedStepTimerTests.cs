namespace Shvlchck.Engine.Tests;

public sealed class FixedStepTimerTests
{
    private readonly FakeClock clock = new(ticksPerSecond: 1000);

    [Fact]
    public void NoStepIsDueBeforeAnyTimePasses()
    {
        FixedStepTimer timer = new(clock, stepsPerSecond: 10);

        Assert.Equal(0, timer.TakeDueSteps());
        Assert.Equal(0f, timer.Blend);
    }

    [Fact]
    public void AStepIsDueExactlyWhenItsTimeHasPassed()
    {
        FixedStepTimer timer = new(clock, stepsPerSecond: 10);

        clock.AdvanceTicks(99);
        Assert.Equal(0, timer.TakeDueSteps());

        clock.AdvanceTicks(1);
        Assert.Equal(1, timer.TakeDueSteps());
        Assert.Equal(0f, timer.Blend);
    }

    [Fact]
    public void BlendIsHowFarTimeIsIntoTheNextStep()
    {
        FixedStepTimer timer = new(clock, stepsPerSecond: 10);

        clock.AdvanceTicks(225);

        Assert.Equal(2, timer.TakeDueSteps());
        Assert.Equal(0.25f, timer.Blend);
    }

    [Fact]
    public void AStallRunsAtMostFiveStepsAndDropsTheRest()
    {
        FixedStepTimer timer = new(clock, stepsPerSecond: 10);

        clock.AdvanceTicks(10_050);

        Assert.Equal(5, timer.TakeDueSteps());
        Assert.Equal(0.5f, timer.Blend);
        Assert.Equal(0, timer.TakeDueSteps());
    }

    [Theory]
    [InlineData(60)]
    [InlineData(7)]
    [InlineData(144)]
    public void NoTimeIsLostWhenStepsDoNotDivideTheClockEvenly(int stepsPerSecond)
    {
        FixedStepTimer timer = new(clock, stepsPerSecond);
        const int Seconds = 1000;
        long steps = 0;

        for (int tick = 0; tick < Seconds * 1000; tick++)
        {
            clock.AdvanceTicks(1);
            steps += timer.TakeDueSteps();
        }

        Assert.Equal(Seconds * stepsPerSecond, steps);
    }

    [Fact]
    public void BlendNeverReachesOne()
    {
        FakeClock preciseClock = new(ticksPerSecond: 1_000_000_000);
        FixedStepTimer timer = new(preciseClock, stepsPerSecond: 1);

        preciseClock.AdvanceTicks(999_999_999);
        timer.TakeDueSteps();

        Assert.True(timer.Blend < 1f);
    }

    [Fact]
    public void SkippedTimeDoesNotBecomeSteps()
    {
        FixedStepTimer timer = new(clock, stepsPerSecond: 10);
        clock.AdvanceTicks(150);
        timer.TakeDueSteps();

        clock.AdvanceTicks(5000);
        timer.SkipElapsedTime();

        Assert.Equal(0, timer.TakeDueSteps());
        Assert.Equal(0.5f, timer.Blend);
    }
}
