namespace Shvlchck.Core.Tests;

public sealed class StepTimeTests
{
    [Fact]
    public void FirstStepStartsAtZeroSeconds()
    {
        Assert.Equal(0, new StepTime(StepNumber: 0, StepsPerSecond: 60).TotalSeconds);
    }

    [Theory]
    [InlineData(60, 60, 1.0)]
    [InlineData(90, 60, 1.5)]
    [InlineData(216_000, 60, 3600.0)]
    public void TotalSecondsComesFromTheStepNumber(long stepNumber, int stepsPerSecond, double expectedSeconds)
    {
        Assert.Equal(expectedSeconds, new StepTime(stepNumber, stepsPerSecond).TotalSeconds);
    }

    [Fact]
    public void StepSecondsIsTheLengthOfOneStep()
    {
        Assert.Equal(0.02f, new StepTime(StepNumber: 7, StepsPerSecond: 50).StepSeconds);
    }
}
