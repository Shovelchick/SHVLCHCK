using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Drawing;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett;

/// <summary>The hero walks and fights in an area that is seen from above. This class connects it to the player and the picture.</summary>
internal sealed class DeepSettGame : Game
{
    private readonly GameData data;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private readonly int pixelsPerTile;
    private readonly SafePlayerFiles playerFiles;
    private readonly RandomNumbers random;
    private GameFiles files;
    private LevelCamera camera;
    private Devices? devices;
    private Painters? painters;
    private bool areBoxesShown;

    /// <summary>Whether anything could move in the last step. Behind a menu everything stands still, and for a moment after a blow.</summary>
    private bool isMoving;

    public DeepSettGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        random = start.Random;
        GameFile gameFile = data.ReadGameFile();
        stepsPerSecond = gameFile.StepsPerSecond;
        pixelsPerTile = gameFile.PixelArt?.PixelsPerUnit
            ?? throw DataMistake.In("game.json", "The game needs 'pixelArt', which says how many pixels a tile has.");
        files = GameFiles.Read(data, stepsPerSecond);

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(files.Menus, settings);
        StartRun();
    }

    /// <summary>Gets the screens that lead through the game.</summary>
    public GameFlow Flow { get; }

    public Area Area => files.Area;

    /// <summary>Gets the hero and the enemies in the area.</summary>
    public AreaRun Run { get; private set; }

    public Hero Hero => Run.Hero;

    /// <summary>Gets what decides which picture of the hero shows.</summary>
    public HeroAnimator Animator { get; private set; }

    /// <summary>Gets what moves the pictures of everything else.</summary>
    public AreaAnimator AreaAnimator { get; private set; }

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
            DrawWordsOfGame(frame, loaded.Texts);
        }
    }

    private void DrawWordsOfGame(Frame frame, TextPainter texts)
    {
        if (Hero.Action == HeroAction.Beaten)
        {
            texts.DrawLines(frame, files.Look.Texts.Beaten);
        }
        else if (Area.Enemies.Count > 0 && Run.Enemies.All.Count == 0)
        {
            texts.DrawLines(frame, files.Look.Texts.AllEnemiesBeaten);
        }
        else if (!Run.Enemies.IsAnyoneAfterHero)
        {
            // In a fight the panel would hide who comes from above.
            texts.DrawHelp(frame, isExported);
        }
    }

    private void DrawGame(Frame frame, Painters loaded)
    {
        // Behind a menu everything would tremble between the last two steps.
        float blend = isMoving ? frame.Blend : 1f;
        Camera view = camera.GetCamera(blend, frame.ScreenSize);
        frame.UseCamera(view);
        frame.Clear(files.Look.Outside);
        TileRange visible = AreaPainter.FindVisibleTiles(frame, view);
        loaded.Area.Draw(frame, visible, Run, Animator, AreaAnimator, blend);

        if (areBoxesShown)
        {
            loaded.Boxes.Draw(frame, visible, Run, blend);
        }

        if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.Menus.Draw(frame, menu);
            loaded.Menus.DrawProblem(frame, playerFiles.Problem, files.Menus.PlayerFiles);
        }
        else
        {
            DrawBeatenShade(frame, loaded.Rectangles);
            loaded.Hits.Draw(frame, Hero, files.Rules.Fight.MostHits);
        }
    }

    /// <summary>Covers the picture more and more until the area starts again.</summary>
    private void DrawBeatenShade(Frame frame, PlainRectangles rectangles)
    {
        const float ProgressAtStart = 0.6f;
        float progress = Hero.Action == HeroAction.Beaten ? Hero.Moment.Progress : 0f;

        if (progress > ProgressAtStart)
        {
            Color shade = files.Look.Fight.BeatenShade;
            float opacity = (progress - ProgressAtStart) / (1f - ProgressAtStart);
            rectangles.CoverScreen(frame, shade with { Alpha = shade.Alpha * opacity });
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        state.Add("area", Area.Name);
        state.Add("feet", Hero.Feet);
        state.Add("velocity", Hero.Walker.Velocity);
        state.Add("facing", Hero.Walker.Facing);
        state.Add("animation", Animator.Player.Animation.Name);
        state.Add("picture", Animator.Player.Frame);
        state.Add("ground", Area.GetMark((int)MathF.Floor(Hero.Feet.X), (int)MathF.Floor(Hero.Feet.Y)));
        state.Add("camera", camera.Center);
        state.Add("areBoxesShown", areBoxesShown);
        state.Add("animationScreen", AnimationScreen?.Viewer.Name);
        state.Add("notice", Notice?.Text);
        FightReport.Add(state, Run);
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
            Run.Step(ReadHeroInput(input));
            isMoving = !Run.StoodStill;
        }

        if (isMoving)
        {
            FollowRun(input.ScreenSize);
        }
    }

    private void FollowRun(ScreenSize screen)
    {
        if (Run.HasStartedAgain)
        {
            CreateAnimators();
            camera.JumpTo(Hero.Feet);
        }

        Animator.Step(Hero.Walker, Hero.Moment);
        AreaAnimator.Step(Run);
        camera.Follow(Hero.Feet, screen);
    }

    private static HeroInput ReadHeroInput(InputState input)
    {
        Vector2 steering = new(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            input.GetStrength("move-up") - input.GetStrength("move-down"));
        return new HeroInput(steering, input.IsDown("walk-slowly"), input.WasPressed("swing"), input.WasPressed("roll"));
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

        if (input.WasPressed("start-again"))
        {
            StartRun();
        }

        if (input.WasPressed("next-area"))
        {
            GoToNextArea();
        }
    }

    private void FollowMenus(GameWindow window, bool wasFullScreen)
    {
        if (Flow.IsNewGame)
        {
            StartRun();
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
        UseFiles(files.AreaFileName, () =>
        {
            StartRun(Hero.Feet);

            if (!Hero.Walker.HasRoom)
            {
                // Her box has grown, or the area has changed around her.
                StartRun();
            }

            return files.Look.Texts.DataWasReadAgain;
        });
    }

    /// <summary>Goes to the area that comes next in the list, to look at it.</summary>
    private void GoToNextArea()
    {
        UseFiles(files.NextAreaFileName, () =>
        {
            StartRun();
            return Area.Name;
        });
    }

    /// <summary>Reads the data files and goes on with them, or shows what is wrong with them.</summary>
    /// <param name="areaFileName">The area to be in.</param>
    /// <param name="start">Starts there and gives the text of the notice.</param>
    private void UseFiles(string areaFileName, Func<string> start)
    {
        try
        {
            GameFiles newFiles = GameFiles.Read(data, stepsPerSecond, areaFileName);
            Painters newPainters = CreatePainters(GetDevices(), newFiles);
            Flow.UseMenus(newFiles.Menus);

            GetPainters().DisposePictures();
            painters = newPainters;
            files = newFiles;
            string text = start();
            AnimationScreen = AnimationScreen is null ? null : CreateAnimationScreen(new SeenMotion(AnimationScreen.Motion, AnimationScreen.Side));

            int noticeSteps = (int)MathF.Ceiling(files.Look.Texts.NoticeSeconds * stepsPerSecond);
            Notice = new Notice(text, IsMistake: false, noticeSteps);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Notice = new Notice(exception.Message, IsMistake: true, StepsLeft: 0);
        }
    }

    /// <summary>Begins with all hits and all enemies.</summary>
    /// <param name="feet">Where the hero begins, or null for the start of the area.</param>
    [MemberNotNull(nameof(Run), nameof(Animator), nameof(AreaAnimator), nameof(camera))]
    private void StartRun(Vector2? feet = null)
    {
        Run = new AreaRun(Area, files.Rules, random, stepsPerSecond, feet);
        CreateAnimators();
        Camera view = new() { ViewHeight = files.Look.View.TilesHigh, MinimumViewWidth = files.Look.View.TilesWide };
        camera = new LevelCamera(files.Camera, view, new Vector2(Area.Map.Columns, Area.Map.Rows), Hero.Feet, stepsPerSecond);
    }

    [MemberNotNull(nameof(Animator), nameof(AreaAnimator))]
    private void CreateAnimators()
    {
        Animator = new HeroAnimator(files.HeroAnimations, files.Hero, Hero.Walker.Facing, stepsPerSecond);
        AreaAnimator = new AreaAnimator(Run, files.Figures, files.Look, stepsPerSecond);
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
        FighterPainter fighters = new(
            from.Look, from.Figures, hero, from.Rules.Walk.Box, new StepTimes(stepsPerSecond), pixelsPerTile, loaded.Graphics);
        PlainRectangles rectangles = new(loaded.PlainSquare);

        return new Painters(
            new AreaPainter(data, from, fighters, pixelsPerTile, loaded.Graphics),
            hero,
            fighters,
            new HitsPainter(from.Look.Fight.Hits, from.Look.View, pixelsPerTile, loaded.Graphics),
            rectangles,
            new BoxPainter(from.Look.Boxes, from.Rules, pixelsPerTile, rectangles),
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
        FighterPainter Fighters,
        HitsPainter Hits,
        PlainRectangles Rectangles,
        BoxPainter Boxes,
        AnimationScreenPainter AnimationScreen,
        TextPainter Texts,
        MenuPainter Menus,
        Font TextFont,
        Font MenuFont)
    {
        /// <summary>Frees the pictures. The fonts stay, because the next painters can use them too.</summary>
        public void DisposePictures()
        {
            Area.Dispose();
            Hero.Dispose();
            Fighters.Dispose();
            Hits.Dispose();
        }
    }
}
