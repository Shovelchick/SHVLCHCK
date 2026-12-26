using System.Numerics;
using System.Text.Json.Nodes;
using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;
using Shvlchck.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>Plays the whole game without a window.</summary>
[Collection(SavedPicture.CollectionName)]
public sealed class SpadeworkGameTests : IDisposable
{
    private readonly TemporaryDataFolder files = new();

    public void Dispose()
    {
        files.Dispose();
    }

    /// <summary>This is the game with its real data. All other tests here have a copy of the numbers.</summary>
    [Fact]
    public void TheRealGameStartsAndCanBePlayed()
    {
        using HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start));
        game.EnterFirstLevel();
        Vector2 start = game.Game.Room.Character.Feet;

        game.Play("wait 10 steps\nhold move-right for 30 steps\nhold jump for 5 steps");

        Assert.True(game.Game.Room.Character.Feet.X > start.X);
        Assert.True(game.Game.Room.Character.Feet.Y > start.Y);
        Assert.Null(game.Game.Notice);
    }

    /// <summary>Without a window nothing opens, but the action must exist and the game must go on.</summary>
    [Fact]
    public void TheLicensesCanBeOpenedDuringTheGame()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        long stepsBefore = game.StepCount;

        game.Play("press show-licenses\nwait 1 step");

        Assert.Equal(stepsBefore + 3, game.StepCount);
    }

    [Theory]
    [InlineData("move-left")]
    [InlineData("move-right")]
    [InlineData("move-down")]
    [InlineData("jump")]
    [InlineData("dig")]
    [InlineData("pause")]
    [InlineData("menu-up")]
    [InlineData("menu-down")]
    [InlineData("menu-left")]
    [InlineData("menu-right")]
    [InlineData("menu-select")]
    [InlineData("menu-back")]
    [InlineData("show-licenses")]
    public void EveryActionOfThePlayerIsOnTheKeyboardAndTheGamepad(string action)
    {
        IReadOnlyList<string> controls = [.. files.Data.ReadInputFile()!.Actions[action].Select(control => control.ToString())];

        Assert.Contains(controls, control => control.StartsWith("Key", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(controls, control => control.StartsWith("Gamepad", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ACharacterThatFallsOutOfTheRoomStartsAgain()
    {
        files.Change("levels/test-room.json", "\"####################\"", "\"#######.############\"");
        files.Change("levels/test-room.json", ".S.rR#Ll.d#b..d##...", ".S..................");
        using HeadlessGame<SpadeworkGame> game = Start();

        while (game.Game.Room.FallCount == 0 && game.StepCount < 200)
        {
            game.Play("hold move-right for 1 step");
        }

        Assert.Equal(1, game.Game.Room.FallCount);
        Assert.Equal(game.Game.Room.Level.Start, game.Game.Room.Character.Feet);
        Assert.Contains("\"falls\": 1", game.GetState().ToJson());
    }

    [Fact]
    public void AKeyReadsTheDataAgainAndRestartsTheRoom()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("hold move-right for 30 steps");

        files.Change("feel.json", "\"tilesPerSecond\": 7", "\"tilesPerSecond\": 3");
        files.Change("levels/test-room.json", ".S.rR#Ll.d#b..d##...", "S..rR#Ll.d#b..d##...");
        files.Change("look.json", "\"noticeSeconds\": 1.5", "\"noticeSeconds\": 0.5");
        game.Play("press read-data-again");

        RoomRun room = game.Game.Room;
        Assert.Equal((3f, new Vector2(0.5f, 1f)), (room.Rules.Feel.Run.TilesPerSecond, room.Character.Feet));
        Assert.False(game.Game.Notice!.IsMistake);

        // The notice goes away after half a second, and the key itself took two steps.
        game.Play("wait 28 steps");
        Assert.NotNull(game.Game.Notice);
        game.Play("wait 1 step");
        Assert.Null(game.Game.Notice);
    }

    [Fact]
    public void AKeyRestartsTheLevelWithAllItsEarth()
    {
        files.Change("levels/test-room.json", "\"=\": {", "\"%\": { \"shape\": \"solid\", \"mark\": \"loose-earth\" }, \"=\": {");
        files.Change("levels/test-room.json", ".S.rR#Ll.d#b..d##...", ".S%rR#Ll.d#b..d##...");
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("hold dig for 20 steps");
        Assert.Equal(1, game.Game.Room.Digger.DugCount);

        game.Play("press restart");

        Assert.Equal((0, TileShape.Solid), (game.Game.Room.Digger.DugCount, game.Game.Room.Map.GetShape(2, 1)));
        Assert.Equal(game.Game.Room.Level.Start, game.Game.Room.Character.Feet);
    }

    /// <summary>A test, and an assistant that cannot see the picture, can read which frame shows.</summary>
    [Fact]
    public void TheStateSaysWhichFrameShows()
    {
        using HeadlessGame<SpadeworkGame> game = Start();

        game.Play("wait 7 steps");
        Assert.Matches("\"name\": \"stand\",\\s+\"frame\": 6,", game.GetState().ToJson());

        // A moment such as a foot that touches the ground is there for exactly the step that reaches it.
        int footsteps = 0;
        game.Play("hold move-right for 60 steps", afterStep: () => footsteps += game.GetState().ToJson().Contains("\"moments\": \"foot-down\"") ? 1 : 0);
        Assert.InRange(footsteps, 2, 5);
    }

    [Fact]
    public void AKeyGoesThroughTheLevels()
    {
        using TemporaryDataFolder twoLevels = new(TestData.PictureFiles);
        using HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start), data: twoLevels.Data);
        game.EnterFirstLevel();
        game.Play("hold move-right for 30 steps");
        Assert.Equal("Scrolling level", game.Game.Room.Level.Name);

        game.Play("press next-level");
        Assert.Equal(("Test room", game.Game.Room.Level.Start), (game.Game.Room.Level.Name, game.Game.Room.Character.Feet));

        // Reading the files again stays in the level, unless the list is too short now.
        game.Play("press read-data-again");
        Assert.Equal("Test room", game.Game.Room.Level.Name);
        twoLevels.Change("levels.json", ", \"levels/test-room.json\"", "");
        game.Play("press read-data-again");
        Assert.Equal("Scrolling level", game.Game.Room.Level.Name);

        game.Play("press next-level");
        Assert.Equal("Scrolling level", game.Game.Room.Level.Name);
    }

    /// <summary>The room is as large as the view, so the camera has nowhere to go.</summary>
    [Fact]
    public void TheStateSaysWhereTheCameraIs()
    {
        using HeadlessGame<SpadeworkGame> game = Start();

        game.Play("hold move-right for 30 steps");

        Assert.Equal(new Vector2(10f, 5.625f), game.Game.View.Center);
        Assert.Matches("\"camera\": \\{\\s+\"x\": 10,\\s+\"y\": 5.625", game.GetState().ToJson());
    }

    [Fact]
    public void AKeyOpensTheAnimationScreenAndTheRoomWaits()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("hold move-right for 20 steps\npress show-animations");
        Vector2 feet = game.Game.Room.Character.Feet;
        AnimationViewer viewer = game.Game.AnimationViewer!;
        Assert.Equal("stand", viewer.Name);

        game.Play("press move-right");
        Assert.NotEqual("stand", viewer.Name);
        game.Play("press move-left\npress move-down");
        Assert.Equal(("stand", 4), (viewer.Name, viewer.Slowness));
        game.Play("press jump");
        Assert.True(viewer.IsPaused);
        int frame = viewer.Player.Frame;
        game.Play("press next-frame");
        Assert.Equal(frame + 1, viewer.Player.Frame);
        game.Play("press previous-frame");
        Assert.Equal(frame, viewer.Player.Frame);
        Assert.Contains("\"animationScreen\"", game.GetState().ToJson());
        Assert.Equal(feet, game.Game.Room.Character.Feet);

        game.Play("press show-animations\nhold move-right for 10 steps");
        Assert.Null(game.Game.AnimationViewer);
        Assert.True(game.Game.Room.Character.Feet.X > feet.X);
    }

    [Fact]
    public void ReadingTheDataAgainKeepsTheChosenAnimation()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("press show-animations\npress move-right\npress move-right");
        string name = game.Game.AnimationViewer!.Name;

        files.Change("look.json", "\"slownesses\": [1, 4, 12]", "\"slownesses\": [8]");
        game.Play("press read-data-again");

        Assert.Equal((name, 8), (game.Game.AnimationViewer.Name, game.Game.AnimationViewer.Slowness));
    }

    [Fact]
    public void TheAnimationScreenShowsTheFrameThatItNames()
    {
        using HeadlessGame<SpadeworkGame> game = StartWithScreenshots();
        byte[] room = game.TakeScreenshot().ToPng();

        game.Play("press show-animations\npress next-frame");
        byte[] first = game.TakeScreenshot().ToPng();
        game.Play("wait 5 steps");
        Assert.Equal(first, game.TakeScreenshot().ToPng());
        game.Play("press next-frame");

        Assert.NotEqual(room, first);
        Assert.NotEqual(first, game.TakeScreenshot().ToPng());
    }

    [Theory]
    [InlineData("feel.json", "\"tilesPerSecond\": 7", "\"tilesPerSecond\": \"fast\"", "SHV")]
    [InlineData("feel.json", "\"secondsToTop\": 0.38", "\"secondsToTop\": 0.38,,", "SHV")]
    [InlineData("levels/test-room.json", ".S.rR#Ll.d#b..d##...", ".S.rR#Ll.d#b..d##..ü", "line 27, column 27")]
    [InlineData("levels.json", "[\"levels/test-room.json\"]", "[]", "needs at least one level")]
    [InlineData("levels.json", "levels/test-room.json", "levels/none.json", "levels/none.json")]
    [InlineData("camera.json", "\"secondsBehind\": 0.15", "\"secondsBehind\": -1", "SHV")]
    [InlineData("look.json", "fonts/plain.json", "fonts/none.json", "fonts/none.json")]
    [InlineData("look.json", "\"slownesses\": [1, 4, 12]", "\"slownesses\": [1, 0]", "'slownesses' needs")]
    [InlineData("look.json", "\"name\": \"tree\"", "\"name\": \"palm\"", "There is no decoration 'palm'. tiles/world.json has")]
    [InlineData("look.json", "tiles/world.json", "tiles/none.json", "tiles/none.json")]
    [InlineData("look.json", "art/near.png", "art/none.png", "art/none.png")]
    [InlineData("tiles/world.json", "art/tiles.png", "art/near.png", "reaches beyond the picture")]
    [InlineData("tiles/world.json", "\"ledge\": { \"x\"", "\"shelf\": { \"x\"", "The 'bodies' of 'ledge' need a piece 'ledge'.")]
    [InlineData("hero.json", "animations/hero.json", "animations/none.json", "animations/none.json")]
    [InlineData("animations/hero.json", "\"step-off\": {", "\"step-out\": {", "needs an animation 'step-off'")]
    [InlineData("rules.json", "\"mostHits\": 3", "\"mostHits\": 0", "SHV")]
    [InlineData("creatures.json", "\"tilesPerSecond\": 1.5", "\"tilesPerSecond\": \"slow\"", "SHV")]
    [InlineData("creatures.json", "animations/frog.json", "animations/pieces.json", "'sit'")]
    [InlineData("look.json", "animations/pieces.json", "animations/bee.json", "'seed'")]
    [InlineData("animations/hero.json", "\"width\": 80", "\"width\": 81", "1280 x 4320")]
    [InlineData("menus.json", "\"volumeStep\": 10", "\"volumeStep\": \"ten\"", "SHV")]
    [InlineData("sounds/sounds.json", "sounds/dig.wav", "sounds/none.wav", "sounds/none.wav")]
    [InlineData("music.json", "\"combat\"", "\"fight\"", "no state 'fight'")]
    [InlineData("music.json", "songs/spadework.song", "songs/none.song", "songs/none.song")]
    [InlineData("music.json", "\"itemGet\"", "\"itemgot\"", "SHV")]
    [InlineData("effects.json", "\"mostAtOnce\": 240", "\"mostAtOnce\": -1", "SHV")]
    public void AMistakeIsShownAndTheGameGoesOnWithTheOldData(string fileName, string oldText, string newText, string expected)
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("hold move-right for 30 steps");
        Vector2 feet = game.Game.Room.Character.Feet;

        files.Change(fileName, oldText, newText);
        game.Play("press read-data-again\nhold move-right for 100 steps");

        Assert.True(game.Game.Notice!.IsMistake);
        Assert.Contains(expected, game.Game.Notice.Text);
        Assert.True(game.Game.Room.Character.Feet.X > feet.X);

        files.Change(fileName, newText, oldText);
        game.Play("press read-data-again");
        Assert.False(game.Game.Notice!.IsMistake);
    }

    [Fact]
    public void ALookWithoutABackgroundIsAMistake()
    {
        files.ChangeJson("look.json", look => look["background"] = new JsonArray());

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => LookFile.Read(files.Data));

        Assert.Contains("'background' needs at least one picture", error.Message);
    }

    /// <summary>Some editors lock a file for a moment while they save it.</summary>
    [Fact]
    public void AFileThatCannotBeReadIsAMistakeToo()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows stops other programs from reading an open file.");
        using HeadlessGame<SpadeworkGame> game = Start();

        using (File.Open(files.GetPath("feel.json"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            game.Play("press read-data-again");
        }

        Assert.Contains("feel.json", game.Game.Notice!.Text);
    }

    [Fact]
    public void AnExportedGameHasNoDevelopmentKeys()
    {
        using HeadlessGame<SpadeworkGame> game = Start(isExported: true);
        game.Play("hold move-right for 30 steps");
        Vector2 feet = game.Game.Room.Character.Feet;

        game.Play("hold move-right and read-data-again for 5 steps");
        game.Play("press show-animations\npress next-level");

        Assert.Null(game.Game.AnimationViewer);
        Assert.Null(game.Game.Notice);
        Assert.True(game.Game.Room.Character.Feet.X > feet.X);
    }

    /// <summary>
    /// The pixels are in the middle of a tile, or a little below and above the line of a slope, so this also shows that the
    /// picture and the ground are the same.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ThePictureShowsTheRoomAndTheCharacter(bool facesRight)
    {
        // With a plain picture behind the level and without plants, the color of every part of the air is known.
        Color air = new(1f, 0f, 1f);
        SavePlainPicture("art/near.png", air);
        files.ChangeJson("look.json", look =>
        {
            look["background"] = new JsonArray(new JsonObject { ["speed"] = 1, ["picture"] = "art/near.png" });
            look["decorations"]!["kinds"] = new JsonArray();
        });
        using HeadlessGame<SpadeworkGame> game = StartWithScreenshots();

        if (!facesRight)
        {
            game.Play("press move-left\nwait 60 steps");
        }

        Assert.Equal(facesRight, game.Game.Room.Character.FacesRight);

        Image picture = game.TakeScreenshot();

        // Blades of grass can stand up to three pixels above the ground, which is a tenth of a tile.
        AssertGround(0.5f, 0.5f);
        AssertColor(air, 0.5f, 4.5f);
        AssertGround(5.5f, 3.95f);
        AssertColor(air, 5.5f, 3.5f);
        AssertGround(4f + 0.5f, 1.7f);
        AssertColor(air, 4f + 0.5f, 1.9f);
        AssertGround(9.5f, 1.45f);
        AssertColor(air, 9.5f, 1.65f);
        AssertShowsTheHero();

        // Her frame is compared pixel by pixel, where it covers the air.
        void AssertShowsTheHero()
        {
            JsonNode sheet = JsonNode.Parse(files.Data.ReadBytes("animations/hero.json"))!;
            Image art = Image.Load(files.Data, sheet["picture"]!.GetValue<string>());
            float pixelsPerTile = sheet["pixelsPerUnit"]!.GetValue<float>();
            (int frameWidth, int frameHeight) = (sheet["frame"]!["width"]!.GetValue<int>(), sheet["frame"]!["height"]!.GetValue<int>());
            (float originX, float originY) = (sheet["frame"]!["originX"]!.GetValue<float>(), sheet["frame"]!["originY"]!.GetValue<float>());
            Vector2 feet = game.Game.Room.Character.Feet;
            int cell = game.Game.Hero.Player.Cell;
            float side = facesRight ? 1f : -1f;
            int columns = art.Width / frameWidth;
            int comparedPixels = 0;

            for (int y = 0; y < originY; y++)
            {
                for (int x = 0; x < frameWidth; x++)
                {
                    Color expected = art.GetPixel((cell % columns * frameWidth) + x, (cell / columns * frameHeight) + y);

                    if (expected.Alpha > 0f)
                    {

                        AssertColor(
                            expected,
                            feet.X + (side * (x + 0.5f - originX) / pixelsPerTile),
                            feet.Y + ((originY - y - 0.5f) / pixelsPerTile));
                        comparedPixels++;
                    }
                }
            }

            Assert.True(comparedPixels > 500);
        }

        void AssertGround(float x, float y)
        {
            Assert.True(GetColor(x, y) != air, $"There is no ground at ({x}, {y}).");
        }

        void AssertColor(Color expected, float x, float y)
        {
            Color color = GetColor(x, y);
            float difference = Math.Abs(color.Red - expected.Red)
                + Math.Abs(color.Green - expected.Green) + Math.Abs(color.Blue - expected.Blue);
            Assert.True(difference < 0.02f, $"The picture has {color} at ({x}, {y}), and not {expected}.");
        }

        Color GetColor(float x, float y)
        {
            const float PixelsPerTile = 64f;
            return picture.GetPixel((int)(x * PixelsPerTile), picture.Height - 1 - (int)(y * PixelsPerTile));
        }
    }

    /// <summary>The keys do nothing for them, so the picture must not name them.</summary>
    [Fact]
    public void PlayersSeeNoHelpForChangingTheData()
    {
        using HeadlessGame<SpadeworkGame> game = StartWithScreenshots();
        using HeadlessGame<SpadeworkGame> exportedGame = StartWithScreenshots(isExported: true);
        using HeadlessGame<SpadeworkGame> gameWithoutThatHelp = StartWithoutDevelopmentHelp();

        byte[] exportedPicture = exportedGame.TakeScreenshot().ToPng();

        Assert.NotEqual(game.TakeScreenshot().ToPng(), exportedPicture);
        Assert.Equal(gameWithoutThatHelp.TakeScreenshot().ToPng(), exportedPicture);

        HeadlessGame<SpadeworkGame> StartWithoutDevelopmentHelp()
        {
            files.Change("look.json", "F5 reads the data files again.  F6 shows each animation.  F7 goes to the next level.", "");
            return StartWithScreenshots();
        }
    }

    /// <summary>The message quotes a character that the font does not have, and drawing such a character is an error.</summary>
    [Fact]
    public void ANoticeAndAMistakeCanBeDrawn()
    {
        using HeadlessGame<SpadeworkGame> game = StartWithScreenshots();
        byte[] withoutNotice = game.TakeScreenshot().ToPng();

        files.Change("levels/test-room.json", ".S.rR#Ll.d#b..d##...", ".S.rR#Ll.d#b..d##..\u6f22");
        game.Play("press read-data-again");
        byte[] withMistake = game.TakeScreenshot().ToPng();
        Assert.Contains("\u6f22", game.Game.Notice!.Text);

        files.Change("levels/test-room.json", ".S.rR#Ll.d#b..d##..\u6f22", ".S.rR#Ll.d#b..d##...");
        game.Play("press read-data-again");
        byte[] withNotice = game.TakeScreenshot().ToPng();

        Assert.NotEqual(withoutNotice, withMistake);
        Assert.NotEqual(withoutNotice, withNotice);
        Assert.NotEqual(withMistake, withNotice);
    }

    /// <summary>When a record of a data file changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (CameraFile.Format.CreateSchema(), "games/Spadework/src/schemas/camera.schema.json"),
            (FeelFile.Format.CreateSchema(), "games/Spadework/src/schemas/feel.schema.json"),
            (CreaturesFile.Format.CreateSchema(), "games/Spadework/src/schemas/creatures.schema.json"),
            (HeroFile.Format.CreateSchema(), "games/Spadework/src/schemas/hero.schema.json"),
            (LevelFile.Format.CreateSchema(), "games/Spadework/src/schemas/level.schema.json"),
            (LevelListFile.Format.CreateSchema(), "games/Spadework/src/schemas/levels.schema.json"),
            (EffectsFile.Format.CreateSchema(), "games/Spadework/src/schemas/effects.schema.json"),
            (LookFile.Format.CreateSchema(), "games/Spadework/src/schemas/look.schema.json"),
            (MenusFile.Format.CreateSchema(), "games/Spadework/src/schemas/menus.schema.json"),
            (MusicFile.Format.CreateSchema(), "games/Spadework/src/schemas/music.schema.json"),
            (SoundsFile.Format.CreateSchema(), "games/Spadework/src/schemas/sounds.schema.json"),
            (RulesFile.Format.CreateSchema(), "games/Spadework/src/schemas/rules.schema.json"),
            (TilePicturesFile.Format.CreateSchema(), "games/Spadework/src/schemas/tiles.schema.json"));
    }

    private void SavePlainPicture(string fileName, Color color)
    {
        const int Size = 64;
        Image picture = new(Size, Size);

        for (int pixel = 0; pixel < Size * Size; pixel++)
        {
            picture.SetPixel(pixel % Size, pixel / Size, color);
        }

        picture.SavePng(files.GetPath(fileName));
    }

    /// <summary>Starts the game and goes into the first level, which most tests here are about.</summary>
    private HeadlessGame<SpadeworkGame> Start(bool isExported = false)
    {
        HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start), data: files.Data, isExported: isExported);
        game.EnterFirstLevel();
        return game;
    }

    private HeadlessGame<SpadeworkGame> StartWithScreenshots(bool isExported = false)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");

        try
        {
            HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(
                start => new SpadeworkGame(start), canTakeScreenshots: true, data: files.Data, isExported: isExported);
            game.EnterFirstLevel();
            return game;
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
            throw;
        }
    }
}
