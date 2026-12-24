namespace Shvlchck.Engine.Tests;

/// <summary>Calls the looks itself instead of waiting for the timer.</summary>
public sealed class StuckGameGuardTests
{
    [Fact]
    public void AGameThatNeverComesBackIsNoticedOnce()
    {
        int notices = 0;
        using StuckGameGuard guard = new(() => notices++);

        Look(guard, StuckGameGuard.MostSeconds - 1);
        Assert.Equal(0, notices);

        Look(guard, 1);
        Assert.Equal(1, notices);

        Look(guard, StuckGameGuard.MostSeconds * 2);
        Assert.Equal(1, notices);
    }

    [Fact]
    public void ALongRunIsNotStuck()
    {
        int notices = 0;
        using StuckGameGuard guard = new(() => notices++);

        for (int round = 0; round < 5; round++)
        {
            Look(guard, StuckGameGuard.MostSeconds - 1);
            guard.ReportProgress();
        }

        Assert.Equal(0, notices);
    }

    private static void Look(StuckGameGuard guard, int times)
    {
        for (int count = 0; count < times; count++)
        {
            guard.Look();
        }
    }
}
