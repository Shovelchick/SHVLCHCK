using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Core.Input;
using Shvlchck.Graphics;
using Shvlchck.Platform.Tests;

namespace Shvlchck.Engine.Tests;

/// <summary>Only the pictures need the graphics card. Those tests are skipped on a computer without one.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed class HeadlessGameTests : IDisposable
{
    private readonly TestGameData files = new();

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void TheGameLoadsAndThenRunsTheWrittenSteps()
    {
        using HeadlessGame<RecordingGame> game = Start();
        Assert.Equal(["load"], game.Game.Calls);

        game.Play("wait 1 step\npress jump");

        Assert.Equal(["load", "step 0 of 30", "step 1 of 30", "step 2 of 30"], game.Game.Calls);
        Assert.Equal([0f, 1f, 0f], game.Game.JumpStrengths);
        Assert.Equal(3, game.StepCount);
        Assert.Contains("\"jumps\": 1", game.GetState().ToJson());
    }

    [Fact]
    public void TheNextScriptGoesOnFromThere()
    {
        using HeadlessGame<RecordingGame> game = Start();
        List<long> stepCounts = [];

        game.Play("hold jump for 2 steps", () => stepCounts.Add(game.StepCount));
        game.Play("wait 1 step", () => stepCounts.Add(game.StepCount));

        Assert.Equal([1, 2, 3], stepCounts);
        Assert.Equal([1f, 1f, 0f], game.Game.JumpStrengths);
        Assert.Equal("step 2 of 30", game.Game.Calls[^1]);
    }

    [Fact]
    public void TheSeedDecidesTheRandomNumbers()
    {
        Assert.Equal(Roll(seed: 4), Roll(seed: 4));
        Assert.NotEqual(Roll(seed: 4), Roll(seed: 5));
    }

    /// <summary>So a test can look at the game that players have, without exporting it.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheGameKnowsWhetherItIsExported(bool isExported)
    {
        bool? whatTheGameHeard = null;

        using HeadlessGame<RecordingGame> game = HeadlessGame.Start(
            start =>
            {
                whatTheGameHeard = start.IsExported;
                return new RecordingGame(start);
            },
            data: files.Data,
            isExported: isExported);

        Assert.Equal(isExported, whatTheGameHeard);
    }

    [Fact]
    public void AGameIsNotExportedUnlessTheTestSaysSo()
    {
        bool? whatTheGameHeard = null;

        using HeadlessGame<RecordingGame> game = Start(start =>
        {
            whatTheGameHeard = start.IsExported;
            return new RecordingGame(start);
        });

        Assert.False(whatTheGameHeard);
    }

    [Fact]
    public void AGameThatClosesItselfStops()
    {
        using HeadlessGame<RecordingGame> game = Start(start => new RecordingGame(start) { LastStep = 1 });

        game.Play("wait 10 steps");
        game.Play("wait 10 steps");

        Assert.True(game.IsClosed);
        Assert.Equal(2, game.StepCount);
    }

    [Fact]
    public void ARecordingIsPlayed()
    {
        using HeadlessGame<RecordingGame> game = Start(seed: 8);

        game.Play(CreateRecording(stepsPerSecond: 30, seed: 8));

        Assert.Equal([0f, 1f, 0.25f, 0.25f], game.Game.JumpStrengths);
    }

    [Theory]
    [InlineData(60, 0, "made with 60 steps per second, but the game now runs with 30")]
    [InlineData(30, 5, "made with the seed 5, but the game started with 0")]
    public void ARecordingOfAnotherGameIsRefused(int stepsPerSecond, int seed, string expected)
    {
        using HeadlessGame<RecordingGame> game = Start();

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => game.Play(CreateRecording(stepsPerSecond, seed)));

        Assert.Equal("SHV4002", error.Code);
        Assert.Contains(expected, error.Message);
        Assert.Equal(0, game.StepCount);
    }

    [Fact]
    public void TheSoundsAreListedWithTheirSteps()
    {
        using HeadlessGame<NoisyGame> game = HeadlessGame.Start(_ => new NoisyGame(), data: files.Data);
        PlayedSound tune = new(Step: 0, "tune.wav", IsMusic: true, Volume: 0.5f, Pan: 0f, Pitch: 1f);
        Assert.Equal([tune], game.PlayedSounds);

        game.Play("wait 2 steps\nhold jump for 1 step");
        PlayedSound hit = new(Step: 3, "hit.wav", IsMusic: false, Volume: 0.75f, Pan: 1f, Pitch: 2f);
        Assert.Equal([tune, hit], game.PlayedSounds);
        Assert.Equal(hit.Step, game.StepCount);

        game.Play("wait 5 steps\npress jump");
        Assert.Equal([tune, hit, hit with { Step = 9 }], game.PlayedSounds);
    }

    [Fact]
    public void ALoopIsListedWithTheStepInWhichItStops()
    {
        using HeadlessGame<NoisyGame> game = HeadlessGame.Start(_ => new NoisyGame(), data: files.Data);
        PlayedSound motor = new(Step: 2, "motor.wav", IsMusic: false, Volume: 0.25f, Pan: 0f, Pitch: 1f) { IsLoop = true };

        game.Play("wait 1 step\nhold duck for 5 steps");
        Assert.Equal(motor, game.PlayedSounds[^1]);

        game.Play("wait 3 steps");
        Assert.Equal(motor with { StoppedStep = 7 }, game.PlayedSounds[^1]);
        Assert.Null(game.PlayedSounds[0].StoppedStep);
    }

    [Fact]
    public void AScreenshotWithoutTheGraphicsCardIsExplained()
    {
        using HeadlessGame<RecordingGame> game = Start();

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => game.TakeScreenshot());

        Assert.Contains("canTakeScreenshots: true", error.Message);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData(", \"smoothEdges\": false", false)]
    [InlineData(", \"smoothEdges\": true", true)]
    public void TheGameFileDecidesWhetherScreenshotsHaveSmoothEdges(string setting, bool areSmooth)
    {
        files.WriteFile("game.json", File.ReadAllText(files.Folder.PathTo("game.json"))
            .Replace("\"stepsPerSecond\": 30", "\"stepsPerSecond\": 30" + setting));
        using HeadlessGame<SlantedGame> game = StartWithScreenshots(_ => new SlantedGame());

        Image picture = game.TakeScreenshot();

        // A mixed pixel is neither the black of the background nor the white of the box.
        Color[] pixels = [.. from y in Enumerable.Range(0, picture.Height)
                             from x in Enumerable.Range(0, picture.Width)
                             select picture.GetPixel(x, y)];
        Assert.Contains(Color.White, pixels);
        Assert.Equal(areSmooth, pixels.Any(pixel => pixel.Red is > 0f and < 1f));
    }

    [Theory]
    [InlineData("", null)]
    [InlineData(", \"pixelArt\": { \"pixelsPerUnit\": 16 }", 16)]
    public void TheGameFileDecidesWhetherTheGameIsPixelArt(string setting, int? artPixelsPerUnit)
    {
        files.WriteFile("game.json", File.ReadAllText(files.Folder.PathTo("game.json"))
            .Replace("\"stepsPerSecond\": 30", "\"stepsPerSecond\": 30" + setting));
        using HeadlessGame<RecordingGame> game = HeadlessGame.Start(
            _ => new RecordingGame(), data: files.Data, screenSize: new ScreenSize(50, 30));

        game.Play("wait 1 step");
        game.DrawFrame();

        ScreenSize expected = new(50, 30) { ArtPixelsPerUnit = artPixelsPerUnit };
        Assert.Equal(expected, game.Game.SteppedSize);
        Assert.Equal(expected, game.Game.DrawnSize);
    }

    [Fact]
    public void AScreenshotShowsTheLastStep()
    {
        using HeadlessGame<RecordingGame> game = StartWithScreenshots();
        game.Play("wait 2 steps");

        Image picture = game.TakeScreenshot();

        Assert.Equal(["load", "step 0 of 30", "step 1 of 30", "draw"], game.Game.Calls);
        Assert.Equal(1f, game.Game.DrawnBlend);
        Assert.Equal(new ScreenSize(40, 20), game.Game.DrawnSize);
        Assert.Equal((40, 20), (picture.Width, picture.Height));

        // The view is 10 units high, so the square covers the middle 10 of the 20 rows.
        Assert.Equal(new Color(1f, 0f, 0f), picture.GetPixel(20, 10));
        Assert.Equal(new Color(0f, 0f, 1f), picture.GetPixel(20, 2));
        Assert.Equal(new Color(0f, 0f, 1f), picture.GetPixel(2, 10));
    }

    [Fact]
    public void AScreenshotCanShowTheStartAndHaveAnotherSize()
    {
        using HeadlessGame<RecordingGame> game = StartWithScreenshots(new ScreenSize(64, 32));

        Image picture = game.TakeScreenshot();

        Assert.Equal((64, 32), (picture.Width, picture.Height));
        Assert.Equal(["load", "draw"], game.Game.Calls);
    }

    [Fact]
    public void EndingAGameTwiceDoesNothingMore()
    {
        HeadlessGame<RecordingGame> game = Start();
        game.Play("wait 1 step");

        game.Dispose();
        game.Dispose();

        // The data came from the test, so the game must not have closed it.
        using HeadlessGame<RecordingGame> nextGame = Start();
        nextGame.Play("wait 1 step");
        Assert.Equal(1, nextGame.StepCount);
    }

    [Fact]
    public void EndingAGameWithScreenshotsTwiceLeavesTheGraphicsCardUsable()
    {
        HeadlessGame<RecordingGame> game = StartWithScreenshots();
        Image picture = game.TakeScreenshot();

        game.Dispose();
        game.Dispose();

        using HeadlessGame<RecordingGame> nextGame = StartWithScreenshots();
        Assert.Equal(picture.GetPixel(20, 10), nextGame.TakeScreenshot().GetPixel(20, 10));
    }

    /// <summary>Four steps in which "jump" has the strengths 0, 1, a quarter and a quarter.</summary>
    private static InputRecording CreateRecording(int stepsPerSecond, int seed)
    {
        InputState input = new(["jump"]);
        InputRecorder recorder = new(input.ActionNames, stepsPerSecond, seed);

        foreach (float strength in (float[])[0f, 1f, 0.25f, 0.25f])
        {
            input.Advance([strength], mousePosition: null, new ScreenSize(40, 20));
            recorder.Add(input);
        }

        return recorder.Finish();
    }

    /// <summary>The run command draws without a graphics card, so it finds this mistake too.</summary>
    [Fact]
    public void ATextureThatIsFreedWhileItIsOnThePictureIsNoticed()
    {
        using HeadlessGame<FreeingGame> game = HeadlessGame.Start(_ => new FreeingGame(), data: files.Data);
        game.DrawFrame();

        game.Game.FreesTooEarly = true;

        Assert.Throws<ObjectDisposedException>(game.DrawFrame);
    }

    private List<int> Roll(int seed)
    {
        using HeadlessGame<RecordingGame> game = Start(seed: seed);
        game.Play("wait 5 steps");
        return game.Game.Rolls;
    }

    private HeadlessGame<RecordingGame> Start(Func<GameStart, RecordingGame>? createGame = null, int seed = 0)
    {
        return HeadlessGame.Start(createGame ?? (start => new RecordingGame(start)), seed, data: files.Data);
    }

    private HeadlessGame<RecordingGame> StartWithScreenshots(ScreenSize? size = null)
    {
        return StartWithScreenshots(_ => new RecordingGame(), size);
    }

    private HeadlessGame<TGame> StartWithScreenshots<TGame>(Func<GameStart, TGame> createGame, ScreenSize? size = null)
        where TGame : Game
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);

        try
        {
            return HeadlessGame.Start(createGame, canTakeScreenshots: true, screenSize: size, data: files.Data);
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
            throw;
        }
    }

    /// <summary>Draws a turned white box on black.</summary>
    private sealed class SlantedGame : Game
    {
        private MeshInstance box;

        protected internal override void Load(GameDevices devices)
        {
            Image white = new(1, 1);
            white.SetPixel(0, 0, Color.White);
            box = new MeshInstance(
                devices.Graphics.CreateMesh(MeshData.CreateBox(new Vector3(4f))), devices.Graphics.CreateTexture(white))
            {
                Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 0.3f),
            };
        }

        protected internal override void Update(StepTime time, InputState input)
        {
        }

        protected internal override void Draw(Frame frame)
        {
            frame.Draw(box);
        }
    }

    /// <summary>Draws a texture, and can free it right after that.</summary>
    private sealed class FreeingGame : Game
    {
        private Texture? texture;

        public bool FreesTooEarly { get; set; }

        protected internal override void Load(GameDevices devices)
        {
            texture = devices.Graphics.CreateTexture(new Image(1, 1));
        }

        protected internal override void Update(StepTime time, InputState input)
        {
        }

        protected internal override void Draw(Frame frame)
        {
            frame.DrawOnScreen(new Sprite(new SpriteSheet(texture!, pixelsPerUnit: 1f)));

            if (FreesTooEarly)
            {
                texture!.Dispose();
            }
        }
    }
}
