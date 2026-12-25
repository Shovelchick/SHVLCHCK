using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>
/// Plays the real game without a window, on the test course of <see cref="TestData"/>, so that new courses do not break these
/// tests.
/// </summary>
public sealed class MarbleRunGameTests : IDisposable
{
    private readonly GameData data = GameData.OpenFolder(TestData.Folder);
    private readonly HeadlessGame<MarbleRunGame> game;

    public MarbleRunGameTests()
    {
        game = HeadlessGame.Start(start => new MarbleRunGame(start), data: data);
        game.Play(TestData.StartFirstCourse);
    }

    private Ball Marble => game.Game.Run.Marble;

    public void Dispose()
    {
        game.Dispose();
        data.Dispose();
    }

    [Fact]
    public void TheWallsHaveSmoothEdges()
    {
        using GameData ownData = GameData.Open(typeof(MarbleRunGame).Assembly);

        Assert.True(ownData.ReadGameFile().SmoothEdges);
    }

    [Fact]
    public void AMarbleThatNobodyPushesStaysAtTheStart()
    {
        Vector3 start = Marble.Position;

        game.Play("wait 600 steps");

        Assert.Equal(start, Marble.Position);
        Assert.True(game.Game.Run.TouchesGround);
        Assert.Equal(0, game.Game.Run.FallCount);
    }

    /// <summary>The start is on flat ground with room on all sides, and the camera of the real game looks at the far end.</summary>
    [Theory]
    [InlineData("push-up", 0f, -1f)]
    [InlineData("push-down", 0f, 1f)]
    [InlineData("push-left", -1f, 0f)]
    [InlineData("push-right", 1f, 0f)]
    [InlineData("push-up and push-right", 0.70710677f, -0.70710677f)]
    public void EachActionPushesTheMarbleInItsDirection(string actions, float x, float z)
    {
        game.Play($"hold {actions} for 10 steps");

        Assert.True(Vector3.Distance(new Vector3(x, 0f, z), Vector3.Normalize(Marble.Velocity)) < 0.001f, $"It moves with {Marble.Velocity}.");
    }

    /// <summary>Two keys at once push as hard as one, and half a stick pushes half as hard.</summary>
    [Fact]
    public void TheStrengthOfThePushFollowsTheStick()
    {
        float oneKey = PlayAndGetSpeed("hold push-up for 5 steps");
        float twoKeys = PlayAndGetSpeed("hold push-up and push-left for 5 steps");
        float halfStick = PlayAndGetSpeed("hold push-up at 0.5 for 5 steps");
        float oppositeKeys = PlayAndGetSpeed("hold push-up and push-down for 5 steps");

        Assert.Equal(oneKey, twoKeys, 0.02f);
        Assert.InRange(halfStick, oneKey * 0.4f, oneKey * 0.52f);
        Assert.Equal(0f, oppositeKeys);
    }

    [Fact]
    public void AMarbleThatFallsOffReturnsToTheStart()
    {
        Vector3 start = Marble.Position;

        // Over the near edge, beside the wall.
        game.Play("hold push-right for 100 steps\nhold push-down for 40 steps");
        float lowest = 0f;
        int steps = 0;

        while (game.Game.Run.FallCount == 0 && steps < 300)
        {
            game.Play("wait 1 step");
            lowest = Math.Min(lowest, Marble.Position.Y);
            steps++;
        }

        Assert.Equal(1, game.Game.Run.FallCount);
        Assert.True(lowest < -3f, $"The marble returned at a height of {lowest}, before anybody could see it fall.");
        Assert.Equal(start, Marble.Position);
        Assert.Equal(Vector3.Zero, Marble.Velocity);

        game.Play("wait 60 steps");
        Assert.Equal(1, game.Game.Run.FallCount);
    }

    [Fact]
    public void TheRestartActionPutsTheMarbleBack()
    {
        Vector3 start = Marble.Position;
        game.Play("hold push-up for 60 steps");
        Assert.NotEqual(start, Marble.Position);

        game.Play("press restart");

        Assert.Equal(start, Marble.Position);
        Assert.Equal(0, game.Game.Run.FallCount);
    }

    /// <summary>The platform waits for 2 seconds at first, and is on its way after 3.</summary>
    [Fact]
    public void TheRestartActionPutsThePlatformBackToo()
    {
        Vector3 start = game.Game.Run.Platforms[0].Position;
        game.Play("wait 180 steps");
        Assert.NotEqual(start, game.Game.Run.Platforms[0].Position);

        game.Play("press restart");

        Assert.Equal(start, game.Game.Run.Platforms[0].Position);
    }

    [Fact]
    public void TheStateSaysWhereTheMarbleIsAndHowItMoves()
    {
        game.Play("hold push-up for 30 steps");

        string state = game.GetState().ToJson();

        string[] names =
        [
            "screen", "selectedMenuText", "note", "settings", "musicVolume", "effectsVolume", "isFullScreen", "bestTimes", "course",
            "number", "count", "name", "state", "secondsLeft", "message",
            "position", "velocity", "speed", "touchesGround", "falls", "checkpointsReached", "returnPlace", "finish",
            "checkpoints", "pitHeight", "bumpers", "platforms", "waitsForMarble", "looseMarbles",
            "rollingSound", "isPlaying", "volume", "pitch", "effects",
        ];

        foreach (string name in names)
        {
            Assert.Contains($"\"{name}\"", state);
        }
    }

    /// <summary>When a record in Files changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (CourseFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/course.schema.json"),
            (EffectsFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/effects.schema.json"),
            (FeelFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/feel.schema.json"),
            (CameraFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/camera.schema.json"),
            (HudFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/hud.schema.json"),
            (LookFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/look.schema.json"),
            (MenusFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/menus.schema.json"),
            (RulesFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/rules.schema.json"),
            (SoundsFile.Format.CreateSchema(), "games/MarbleRun/src/schemas/sounds.schema.json"));
    }

    private float PlayAndGetSpeed(string script)
    {
        game.Play("press restart\n" + script);
        return Marble.Velocity.Length();
    }
}
