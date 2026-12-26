using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Spadework.Tests.Rules;

public sealed class CollectingTests
{
    [Fact]
    public void SheCollectsEachSeedOnce()
    {
        RoomPlayer player = new(
            ".......",
            ".S.oo.o",
            "#######");

        player.Hold(60, direction: 1f).Hold(60, direction: -1f);

        Assert.Equal((3, 3), (player.Room.Collectables.SeedCount, player.Count(RoomEventKind.SeedCollected)));
        Assert.DoesNotContain(true, Enumerable.Range(0, 3).Select(player.Room.Collectables.IsSeedVisible));
    }

    [Fact]
    public void WhatIsInTheEarthCanBeSeenAndCollectedOnlyAfterDigging()
    {
        RoomPlayer player = new(
            "..g....",
            ".Ss....",
            "#######");
        player.Hold(2);
        Assert.False(player.Room.Collectables.IsGoldenEggVisible || player.Room.Collectables.IsSeedVisible(0));
        Assert.True(player.Room.Collectables.IsSeedLeft(0));

        player.HoldUntil(() => player.Room.Digger.DugCount == 1, dig: true);
        Assert.True(player.Room.Collectables.IsGoldenEggVisible);
        player.HoldUntil(() => player.Room.Digger.DugCount == 2, dig: true);
        Assert.True(player.Room.Collectables.IsSeedVisible(0));

        player.Hold(20, direction: 1f);
        Assert.True(player.Room.Collectables.HasGoldenEgg);
        Assert.Equal(1, player.Room.Collectables.SeedCount);
        Assert.Equal(1, player.Count(RoomEventKind.GoldenEggCollected));
    }
}
