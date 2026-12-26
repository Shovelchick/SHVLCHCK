using System.Numerics;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Spadework.Tests.Rules;

/// <summary>Spikes, pits, checkpoints and the exit.</summary>
public sealed class HitTests
{
    [Fact]
    public void SpikesHurtAndThrowHerBack()
    {
        RoomPlayer player = CreateRoomWithSpikes();

        player.HoldUntil(() => player.Count(RoomEventKind.Hurt) == 1, direction: 1f);

        Assert.Equal(2, player.Room.Health.HitsLeft);
        Assert.True(player.Room.Health.IsSafe && player.Room.IsHeld);
        Assert.Equal(HeroAction.Hurt, player.Room.StartedAction);
        float place = player.Feet.X;

        // The player cannot steer her for a moment, so she goes back although the button for the other way is held.
        player.Hold(10, direction: 1f);
        Assert.True(player.Feet.X < place);
        Assert.Equal(HeroAction.None, player.Room.StartedAction);
    }

    [Fact]
    public void AfterAHitNothingHurtsHerForAWhile()
    {
        RoomPlayer player = CreateRoomWithSpikes();
        player.HoldUntil(() => player.Count(RoomEventKind.Hurt) == 1, direction: 1f);

        // She runs back into the spikes and stands in them.
        player.Hold(TestRules.StepsWithoutControl);
        player.HoldUntil(() => player.Feet.X >= 5.5f, direction: 1f);
        Assert.Equal(1, player.Count(RoomEventKind.Hurt));

        player.HoldUntil(() => player.Count(RoomEventKind.Hurt) == 2);
        Assert.Equal(1, player.Room.Health.HitsLeft);
    }

    [Fact]
    public void TheLastHitLeadsBackToTheStartWithAllHits()
    {
        RoomPlayer player = new(
            "...............",
            "...............",
            ".S...^^^^^^^^^^",
            "###############");

        player.HoldUntil(() => player.Room.BeatenCount == 1, direction: 1f);

        Assert.Equal((2, 1), (player.Count(RoomEventKind.Hurt), player.Count(RoomEventKind.Beaten)));
        Assert.Equal(player.Room.Level.Start, player.Feet);
        Assert.Equal(3, player.Room.Health.HitsLeft);
        Assert.True(player.Room.Health.IsSafe);
        Assert.False(player.Room.IsHeld);
    }

    [Fact]
    public void OneFallLeadsBackToTheLastCheckpoint()
    {
        RoomPlayer player = CreateRoomWithPit();

        player.HoldUntil(() => player.Room.FallCount == 1, direction: 1f);

        Assert.Equal([RoomEventKind.CheckpointReached, RoomEventKind.Fell], player.Events);
        Assert.Equal(new Vector2(3.5f, 1f), player.Feet);
        Assert.Equal((0, 1), (player.Room.CheckpointIndex, player.Room.ReturnCount));
    }

    [Fact]
    public void WhatSheHasStaysAfterAFall()
    {
        RoomPlayer player = new(
            "..........",
            "..........",
            ".S%o......",
            "#####...##");
        player.Hold(2);
        player.HoldUntil(() => player.Room.Digger.DugCount == 1, direction: 0f, dig: true);
        player.HoldUntil(() => player.Room.FallCount == 1, direction: 1f);

        Assert.Equal(1, player.Room.Collectables.SeedCount);
        Assert.Equal(1, player.Room.Digger.DugCount);
        Assert.Equal(player.Room.Level.Start, player.Feet);
    }

    [Fact]
    public void TheCheckpointThatSheTouchedLastCounts()
    {
        RoomPlayer player = new(
            "...........",
            "...........",
            ".S.C...C...",
            "###########");
        player.HoldUntil(() => player.Room.CheckpointIndex == 1, direction: 1f);
        player.HoldUntil(() => player.Room.CheckpointIndex == 0, direction: -1f);

        // Standing in one does not reach it again and again.
        player.Hold(30);
        Assert.Equal(3, player.Count(RoomEventKind.CheckpointReached));
    }

    [Fact]
    public void TheExitEndsTheLevelAndSheStaysThere()
    {
        RoomPlayer player = new(
            "........",
            "........",
            ".S..E^..",
            "########");

        player.HoldUntil(() => player.Room.IsFinished, direction: 1f);
        player.Hold(20, direction: 1f);
        Vector2 place = player.Feet;
        player.Hold(100, direction: 1f, jump: true, dig: true);

        Assert.Equal([RoomEventKind.LevelFinished], player.Events);
        Assert.Equal(place, player.Feet);
        Assert.Equal(3, player.Room.Health.HitsLeft);
    }

    [Fact]
    public void JumpingThroughTheExitDoesNotEndTheLevel()
    {
        RoomPlayer player = new(
            ".........",
            ".........",
            ".........",
            ".........",
            ".SE......",
            "#########");
        player.Hold(2).Hold(1, direction: 1f, jump: true);

        player.HoldUntil(() => player.Room.Character.IsOnGround, direction: 1f, jump: true);

        Assert.False(player.Room.IsFinished);
    }

    private static RoomPlayer CreateRoomWithSpikes()
    {
        return new RoomPlayer(
            "..........",
            "..........",
            ".S...^....",
            "##########");
    }

    private static RoomPlayer CreateRoomWithPit()
    {
        return new RoomPlayer(
            "..........",
            "..........",
            ".S.C......",
            "#####...##");
    }
}
