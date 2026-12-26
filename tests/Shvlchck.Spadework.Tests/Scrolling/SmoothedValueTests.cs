using Shvlchck.Games.Spadework.Scrolling;

namespace Shvlchck.Spadework.Tests.Scrolling;

public sealed class SmoothedValueTests
{
    [Fact]
    public void ItStaysBehindAMovingGoalByTheGivenTime()
    {
        const float SpeedOfGoal = 6f;
        SmoothedValue value = new(secondsBehind: 0.25f, stepsPerSecond: 60);

        for (int step = 1; step <= 300; step++)
        {
            value.StepTo(SpeedOfGoal * step / 60f);
        }

        // The goal moves in steps, so half a step more or less is as exact as it can be.
        Assert.InRange((SpeedOfGoal * 5f) - value.Value, 1.4f, 1.6f);
    }

    [Fact]
    public void ItGoesToAGoalThatStandsStillAndNeverPastIt()
    {
        SmoothedValue value = new(secondsBehind: 0.2f, stepsPerSecond: 60);
        float previous = 0f;

        for (int step = 0; step < 120; step++)
        {
            value.StepTo(5f);
            Assert.InRange(value.Value, previous, 5f);
            previous = value.Value;
        }

        Assert.InRange(value.Value, 4.99f, 5f);
    }

    [Fact]
    public void MoreStepsGiveTheSameMovement()
    {
        SmoothedValue slow = new(secondsBehind: 0.3f, stepsPerSecond: 30);
        SmoothedValue fast = new(secondsBehind: 0.3f, stepsPerSecond: 240);

        for (int step = 0; step < 30; step++)
        {
            slow.StepTo(5f);

            for (int part = 0; part < 8; part++)
            {
                fast.StepTo(5f);
            }

            Assert.InRange(slow.Value - fast.Value, -0.001f, 0.001f);
        }
    }

    [Fact]
    public void WithoutTimeItIsAtTheGoalAtOnce()
    {
        SmoothedValue value = new(secondsBehind: 0f, stepsPerSecond: 60);

        value.StepTo(5f);

        Assert.Equal(5f, value.Value);
    }

    [Fact]
    public void AfterAJumpItStandsStill()
    {
        SmoothedValue value = new(secondsBehind: 0.2f, stepsPerSecond: 60);
        value.StepTo(5f);

        value.JumpTo(2f);
        value.StepTo(2f);

        Assert.Equal(2f, value.Value);
    }
}
