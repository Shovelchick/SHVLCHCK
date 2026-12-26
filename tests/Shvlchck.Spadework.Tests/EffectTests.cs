using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Spadework.Tests;

/// <summary>Dust, earth and sparks.</summary>
public sealed class EffectTests : IDisposable
{
    private const int StepsPerSecond = 60;

    private readonly TemporaryDataFolder files = new();

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void ABurstFliesAndIsGoneAfterItsTime()
    {
        EffectCloud cloud = new(mostAtOnce: 100, StepsPerSecond, pixelsPerTile: 32);

        cloud.Add(CreateBurst(count: 10), new Vector2(3f, 2f));
        Assert.Equal(10, cloud.Count);
        Steps(cloud, StepsPerSecond / 5);
        Assert.Equal(10, cloud.Count);

        // None lives longer than the burst says.
        Steps(cloud, StepsPerSecond);
        Assert.Equal(0, cloud.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public void ThereAreNeverMoreThanTheDataAllows(int mostAtOnce)
    {
        EffectCloud cloud = new(mostAtOnce, StepsPerSecond, pixelsPerTile: 32);

        cloud.Add(CreateBurst(count: 20), Vector2.Zero);
        cloud.Add(CreateBurst(count: 20), Vector2.Zero);

        Assert.Equal(mostAtOnce, cloud.Count);
    }

    [Theory]
    [InlineData(false, "hold jump for 3 steps")]
    [InlineData(false, "hold move-right for 40 steps")]
    [InlineData(true, "hold dig for 20 steps")]
    public void WhatSheDoesRaisesDust(bool hasLooseEarth, string script)
    {
        if (hasLooseEarth)
        {
            files.Change("levels/test-room.json", "\"=\": {", "\"%\": { \"shape\": \"solid\", \"mark\": \"loose-earth\" }, \"=\": {");
            files.Change("levels/test-room.json", ".S.rR#Ll.d#b..d##...", ".S%rR#Ll.d#b..d##...");
        }

        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();
        game.Play("wait 10 steps");
        Assert.Equal(0, game.Game.Effects.Count);
        int most = 0;

        game.Play(script, afterStep: () => most = Math.Max(most, game.Game.Effects.Count));

        Assert.True(most > 0);
    }

    [Fact]
    public void DustStandsStillBehindThePauseAndIsGoneInANewLevel()
    {
        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();
        game.Play("wait 10 steps\nhold jump for 3 steps\npress pause");
        int count = game.Game.Effects.Count;
        Assert.True(count > 0);

        game.Play("wait 200 steps");
        Assert.Equal(count, game.Game.Effects.Count);

        game.Play("press menu-down\nhold menu-select for 1 step");
        Assert.Equal(0, game.Game.Effects.Count);
    }

    private static Burst CreateBurst(int count)
    {
        return new Burst
        {
            Color = Color.White,
            Count = count,
            Pixels = 2,
            Seconds = 0.6f,
            Spread = 0.2f,
            Speed = 1f,
            UpwardSpeed = 2f,
            Gravity = 4f,
        };
    }

    private static void Steps(EffectCloud cloud, int count)
    {
        for (int step = 0; step < count; step++)
        {
            cloud.Step();
        }
    }

    private HeadlessGame<SpadeworkGame> StartInTheRoom()
    {
        HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start), data: files.Data);
        game.EnterFirstLevel();
        return game;
    }
}
