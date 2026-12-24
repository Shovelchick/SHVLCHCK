using System.Numerics;
using System.Text.Json.Nodes;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Drawing;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.MarbleRun.Tests.Drawing;

/// <summary>Dust and sparks: when they appear, how long they stay, and that they never change the game.</summary>
public sealed class EffectTests : IDisposable
{
    private const float StepSeconds = 1f / 60f;

    private readonly GameData data = GameData.OpenFolder(TestData.Folder);
    private readonly EffectsFile file;
    private readonly HeadlessGame<MarbleRunGame> game;

    public EffectTests()
    {
        file = data.Read(EffectsFile.FileName, EffectsFile.Format);
        game = HeadlessGame.Start(start => new MarbleRunGame(start), data: data);
        game.Play(TestData.StartFirstCourse);
    }

    private int Count => (int)JsonNode.Parse(game.GetState().ToJson())!["effects"]!;

    public void Dispose()
    {
        game.Dispose();
        data.Dispose();
    }

    [Fact]
    public void ABurstDisappearsAfterItsTime()
    {
        Burst burst = file.Landing with { Count = 5, Seconds = 0.5f };
        ParticleCloud cloud = new(mostAtOnce: 100);
        cloud.Add(burst, Vector3.Zero);
        Assert.Equal(5, cloud.Count);

        Step(cloud, 29);
        Assert.Equal(5, cloud.Count);

        Step(cloud, 2);
        Assert.Equal(0, cloud.Count);
    }

    [Fact]
    public void ThereAreNeverTooMany()
    {
        ParticleCloud cloud = new(mostAtOnce: 12);
        cloud.Add(file.Landing with { Count = 10 }, Vector3.Zero);
        cloud.Add(file.Landing with { Count = 10 }, Vector3.Zero);
        Assert.Equal(12, cloud.Count);

        cloud.Clear();
        Assert.Equal(0, cloud.Count);
    }

    [Fact]
    public void OnlyAFastMarbleRaisesDust()
    {
        game.Play("hold push-right at 0.3 for 60 steps");
        Assert.True(game.Game.Run.RollingSpeed < file.DustSpeed);
        Assert.Equal(0, Count);

        game.Play("press restart\nhold push-right for 60 steps");
        Assert.True(Count > 0);
    }

    [Fact]
    public void AHardHitMakesSparksThatStandStillBehindAMenu()
    {
        game.Play("hold push-left for 10 steps");
        int steps = 0;

        while (Count == 0 && steps < 120)
        {
            game.Play("hold push-left for 1 step");
            steps++;
        }

        Assert.Equal(file.Hit.Count, Count);

        game.Play("press pause\nwait 120 steps");
        Assert.Equal(file.Hit.Count, Count);

        game.Play("press pause\nwait 120 steps");
        Assert.Equal(0, Count);
    }

    /// <summary>Everybody must get the same game from the same input, whatever the effects look like.</summary>
    [Fact]
    public void EffectsNeverChangeTheGame()
    {
        const string Script = "hold push-up and push-right for 90 steps\nhold push-down for 90 steps";
        using TemporaryDataFolder folder = new();
        folder.Write(
            EffectsFile.FileName,
            folder.Read(EffectsFile.FileName).Replace("\"mostAtOnce\": 200", "\"mostAtOnce\": 0", StringComparison.Ordinal));
        using GameData dataWithoutEffects = GameData.OpenFolder(folder.Path);
        using HeadlessGame<MarbleRunGame> without = HeadlessGame.Start(start => new MarbleRunGame(start), data: dataWithoutEffects);
        without.Play(TestData.StartFirstCourse);
        int most = 0;

        without.Play(Script);
        game.Play(Script, afterStep: () => most = Math.Max(most, Count));

        Assert.True(most > 0);
        Assert.Equal(without.Game.Run.Marble.Position, game.Game.Run.Marble.Position);
        Assert.Equal(without.Game.Run.Marble.Velocity, game.Game.Run.Marble.Velocity);
    }

    private static void Step(ParticleCloud cloud, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            cloud.Step(StepSeconds);
        }
    }
}
