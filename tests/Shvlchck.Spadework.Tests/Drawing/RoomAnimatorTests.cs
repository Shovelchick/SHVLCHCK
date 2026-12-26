using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Spadework.Tests.Platforming;
using Shvlchck.Spadework.Tests.Rules;

namespace Shvlchck.Spadework.Tests.Drawing;

public sealed class RoomAnimatorTests
{
    private readonly RoomPlayer player = new(
        "...........",
        "...........",
        ".S.C..C.E.B",
        "###########");

    private readonly RoomAnimator animator;

    public RoomAnimatorTests()
    {
        using GameData data = GameData.OpenFolder(TestData.Folder);
        animator = new RoomAnimator(player.Room, RoomFiles.Read(data, TestFeel.StepsPerSecond, withTestLevels: true), TestFeel.StepsPerSecond);
    }

    [Fact]
    public void OnlyTheLastCheckpointHasItsFlagUp()
    {
        Assert.Equal(["checkpoint", "checkpoint"], GetFlags());

        HoldUntil(() => player.Room.CheckpointIndex == 0);
        Assert.Equal(["checkpoint-rising", "checkpoint"], GetFlags());

        HoldUntil(() => player.Room.CheckpointIndex == 1);
        Assert.Equal(["checkpoint", "checkpoint-rising"], GetFlags());
    }

    [Fact]
    public void TheExitOpensWhenSheIsThere()
    {
        Assert.Equal("exit", animator.Exit.Animation.Name);

        HoldUntil(() => player.Room.IsFinished);

        Assert.Equal("exit-opening", animator.Exit.Animation.Name);
    }

    [Fact]
    public void ACreatureShowsWhatItDoes()
    {
        Assert.Equal("walk", animator.GetCreature(0).Animation.Name);

        player.Room.Creatures.Squash(player.Room.Creatures.All[0]);
        HoldUntil(() => true);

        Assert.Equal("squashed", animator.GetCreature(0).Animation.Name);
    }

    private string[] GetFlags()
    {
        return [animator.GetCheckpoint(0).Animation.Name, animator.GetCheckpoint(1).Animation.Name];
    }

    private void HoldUntil(Func<bool> isDone)
    {
        do
        {
            player.Hold(1, direction: 1f);
            animator.Step();
        }
        while (!isDone());
    }
}
