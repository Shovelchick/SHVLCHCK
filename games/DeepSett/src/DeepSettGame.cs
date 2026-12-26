using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Drawing;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.DeepSett;

/// <summary>The hero walks through an area that is seen from above. This class connects it to the player and the picture.</summary>
internal sealed class DeepSettGame : Game
{
    private readonly GameData data;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private readonly int pixelsPerTile;
    private readonly SafePlayerFiles playerFiles;
    private GameFiles files;
    private LevelCamera camera;
    private Devices? devices;
    private Painters? painters;
    private bool areBoxesShown;

    /// <summary>Whether the hero could move in the last step. Behind a menu everything stands still.</summary>
    private bool isMoving;

    public DeepSettGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        GameFile gameFile = data.ReadGameFile();
        stepsPerSecond = gameFile.StepsPerSecond;
        pixelsPerTile = gameFile.PixelArt?.PixelsPerUnit
            ?? throw DataMistake.In("game.json", "The game needs 'pixelArt', which says how many pixels a tile has.");
        files = GameFiles.Read(data, stepsPerSecond);

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(files.Menus, settings);
        PutHeroAt(files.Area.Start);
    }

    /// <summary>Gets the screens that lead through the game.</summary>
    public GameFlow Flow { get; }

    public Area Area => files.Area;

    public Walker Hero { get; private set; }

    /// <summary>Gets what decides which picture of the hero shows.</summary>
    public HeroAnimator Animator { get; private set; }

    /// <summary>Gets the screen that shows every movement of the hero, or null while the game is played.</summary>
    public AnimationScreen? AnimationScreen { get; private set; }

    /// <summary>Gets what happened when the data files were read again, for a short time.</summary>
    public Notice? Notice { get; private set; }

    protected override void Load(GameDevices gameDevices)
    {
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        SpriteSheet plainSquare = new(gameDevices.Graphics.CreateTexture(whitePixel), pixelsPerUnit: 1f);

        devices = new Devices(gameDevices.Window, gameDevices.Graphics, plainSquare);
        painters = CreatePainters(devices, files);
        devices.Window.IsFullScreen = Flow.Settings.Current.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        Notice = Notice?.Step();

        if (!isExported)
        {
            UseDevelopmentKeys(input);
        }

        if (AnimationScreen is null)
        {
            Play(input);
        }
        else
        {
            isMoving = false;
            UseAnimationScreen(AnimationScreen, input);
        }
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();

        if (AnimationScreen is null)
        {
            DrawGame(frame, loaded);
        }
        else
        {
            loaded.AnimationScreen.Draw(frame, AnimationScreen);
        }

        if (Notice is not null)
        {
            loaded.Texts.DrawNotice(frame, Notice);
        }
        else if (AnimationScreen is not null)
        {
            loaded.Texts.DrawLines(frame, loaded.AnimationScreen.GetTitle(AnimationScreen), files.Look.AnimationScreen.Help);
        }
        else if (Flow.Menu is null)
        {
            loaded.Texts.DrawHelp(frame, isExported);
        }
    }

    private void DrawGame(Frame frame, Painters loaded)
    {
        // Behind a menu everything would tremble between the last two steps.
        float blend = isMoving ? frame.Blend : 1f;
        Camera view = camera.GetCamera(blend, frame.ScreenSize);
        frame.UseCamera(view);
        frame.Clear(files.Look.Outside);
        loaded.Area.Draw(frame, view, Area, Hero, Animator, blend);

        if (areBoxesShown)
        {
            loaded.Area.DrawBoxes(frame, view, Area, Hero, blend);
        }

        if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.Menus.Draw(frame, menu);
            loaded.Menus.DrawProblem(frame, playerFiles.Problem, files.Menus.PlayerFiles);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        state.Add("area", Area.Name);
        state.Add("feet", Hero.Feet);
        state.Add("velocity", Hero.Velocity);
        state.Add("facing", Hero.Facing);
        state.Add("animation", Animator.Player.Animation.Name);
        state.Add("picture", Animator.Player.Frame);
        state.Add("ground", Area.GetMark((int)MathF.Floor(Hero.Feet.X), (int)MathF.Floor(Hero.Feet.Y)));
        state.Add("camera", camera.Center);
        state.Add("areBoxesShown", areBoxesShown);
        state.Add("animationScreen", AnimationScreen?.Viewer.Name);
        state.Add("notice", Notice?.Text);
        state.Add("playerFileProblem", playerFiles.Problem);
        Flow.Settings.Current.ReportState(state.AddGroup("settings"));
    }

    private void Play(InputState input)
    {
        bool wasFullScreen = Flow.Settings.Current.IsFullScreen;
        isMoving = Flow.Step(MenuInput.Read(input));
        FollowMenus(GetDevices().Window, wasFullScreen);

        if (isMoving)
        {
            Hero.Step(ReadSteering(input), isSlow: input.IsDown("walk-slowly"));
            Animator.Step(Hero);
            camera.Follow(Hero.Feet, input.ScreenSize);
        }
    }

    private static Vector2 ReadSteering(InputState input)
    {
        return new Vector2(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            input.GetStrength("move-up") - input.GetStrength("move-down"));
    }

    private static void UseAnimationScreen(AnimationScreen screen, InputState input)
    {
        ChooseWithKeys(input, "move-left", "move-right", screen.ChooseMotion);
        ChooseWithKeys(input, "move-down", "move-up", screen.Turn);
        ChooseWithKeys(input, "previous-frame", "next-frame", screen.Viewer.MoveByFrame);

        if (input.WasPressed("pause-animation"))
        {
            screen.Viewer.TogglePause();
        }

        if (input.WasPressed("change-speed"))
        {
            screen.Viewer.ChangeSpeed();
        }

        screen.Viewer.Step();
    }

    private static void ChooseWithKeys(InputState input, string before, string next, Action<int> choose)
    {
        if (input.WasPressed(before))
        {
            choose(-1);
        }

        if (input.WasPressed(next))
        {
            choose(1);
        }
    }

    /// <summary>These are only for tuning. The data of an exported game never changes.</summary>
    private void UseDevelopmentKeys(InputState input)
    {
        if (input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        if (input.WasPressed("show-boxes"))
        {
            areBoxesShown = !areBoxesShown;
        }

        if (input.WasPressed("show-animations"))
        {
            AnimationScreen = AnimationScreen is null ? CreateAnimationScreen(Animator.Shown) : null;
        }
    }

    private void FollowMenus(GameWindow window, bool wasFullScreen)
    {
        if (Flow.IsNewGame)
        {
            PutHeroAt(Area.Start);
        }

        // The window may refuse, so this is asked for only when the player switches it.
        if (Flow.Settings.Current.IsFullScreen != wasFullScreen)
        {
            window.IsFullScreen = Flow.Settings.Current.IsFullScreen;
        }

        // Every exported game must let the player read these.
        if (Flow.AreLicensesRequested)
        {
            window.ShowLicenses();
        }

        if (Flow.IsQuitRequested)
        {
            window.Close();
        }
    }

    /// <summary>Uses the data files as they are now. With a mistake in them, the game goes on with what it had.</summary>
    private void ReadDataAgain()
    {
        try
        {
            GameFiles newFiles = GameFiles.Read(data, stepsPerSecond);
            Painters newPainters = CreatePainters(GetDevices(), newFiles);
            Flow.UseMenus(newFiles.Menus);

            GetPainters().Area.Dispose();
            GetPainters().Hero.Dispose();
            painters = newPainters;
            files = newFiles;
            PutHeroAt(Hero.Feet);

            if (!Hero.HasRoom)
            {
                // Her box has grown, or the area has changed around her.
                PutHeroAt(Area.Start);
            }

            AnimationScreen = AnimationScreen is null ? null : CreateAnimationScreen(new SeenMotion(AnimationScreen.Motion, AnimationScreen.Side));

            int noticeSteps = (int)MathF.Ceiling(files.Look.Texts.NoticeSeconds * stepsPerSecond);
            Notice = new Notice(files.Look.Texts.DataWasReadAgain, IsMistake: false, noticeSteps);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Notice = new Notice(exception.Message, IsMistake: true, StepsLeft: 0);
        }
    }

    [MemberNotNull(nameof(Hero), nameof(Animator), nameof(camera))]
    private void PutHeroAt(Vector2 feet)
    {
        Hero = new Walker(Area.Map, files.Walk, feet, stepsPerSecond);
        Animator = new HeroAnimator(files.HeroAnimations, files.Hero, Hero.Facing, stepsPerSecond);
        Camera view = new() { ViewHeight = files.Look.View.TilesHigh, MinimumViewWidth = files.Look.View.TilesWide };
        camera = new LevelCamera(files.Camera, view, new Vector2(Area.Map.Columns, Area.Map.Rows), feet, stepsPerSecond);
    }

    private AnimationScreen CreateAnimationScreen(SeenMotion shown)
    {
        return new AnimationScreen(files.HeroAnimations, files.Look.AnimationScreen, shown, stepsPerSecond);
    }

    private Painters CreatePainters(Devices loaded, GameFiles from)
    {
        // The fonts come first, because they can fail. A font stays when it is still the same one.
        Font textFont = LoadFont(from.Look.Texts.Font, files.Look.Texts.Font, painters?.TextFont, loaded.Graphics);
        Font menuFont = LoadFont(from.Menus.Style.Font, files.Menus.Style.Font, painters?.MenuFont, loaded.Graphics);

        HeroPicture hero = new(from.HeroAnimations, from.Look.HeroShadow, pixelsPerTile, loaded.Graphics);

        return new Painters(
            new AreaPainter(from.Look, hero, from.Walk.Box, pixelsPerTile, loaded.PlainSquare, loaded.Graphics),
            hero,
            new AnimationScreenPainter(from.Look.AnimationScreen, from.Look.View, hero, loaded.PlainSquare),
            new TextPainter(from.Look.Texts, from.Look.View, textFont, loaded.PlainSquare),
            new MenuPainter(from.Menus.Style, menuFont, loaded.Graphics),
            textFont,
            menuFont);
    }

    private Font LoadFont(string name, string loadedName, Font? loadedFont, GraphicsDevice graphics)
    {
        return loadedFont is not null && name == loadedName ? loadedFont : Font.Load(data, name, graphics);
    }

    private Devices GetDevices()
    {
        return devices ?? throw CreateNotLoadedError();
    }

    private Painters GetPainters()
    {
        return painters ?? throw CreateNotLoadedError();
    }

    private static InvalidOperationException CreateNotLoadedError()
    {
        return new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading, and stays until the end.</summary>
    private sealed record Devices(GameWindow Window, GraphicsDevice Graphics, SpriteSheet PlainSquare);

    /// <summary>What draws, which depends on the data files, so it is made again when they are read again.</summary>
    private sealed record Painters(
        AreaPainter Area,
        HeroPicture Hero,
        AnimationScreenPainter AnimationScreen,
        TextPainter Texts,
        MenuPainter Menus,
        Font TextFont,
        Font MenuFont);
}
