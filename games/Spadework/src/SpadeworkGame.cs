using System.Diagnostics.CodeAnalysis;
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Playback;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Spadework;

/// <summary>Someone digs through level after level. This class connects the level to the player, the picture and the sound.</summary>
internal sealed class SpadeworkGame : Game
{
    private readonly GameData data;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private readonly SafePlayerFiles playerFiles;
    private RoomFiles files;
    private Devices? devices;
    private Painters? painters;

    public SpadeworkGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        stepsPerSecond = data.ReadGameFile().StepsPerSecond;
        files = RoomFiles.Read(data, stepsPerSecond, withTestLevels: !isExported);
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(
            files.Menus, files.GetLevelSummaries(), files.PlayerLevelCount, settings, new Progress(playerFiles), stepsPerSecond);
        Effects = CreateEffects(files);
        SetUpLevel();
    }

    /// <summary>Gets the screens that lead through the game.</summary>
    public GameFlow Flow { get; }

    /// <summary>Gets the level that is played now. Behind the title screen it waits at its start.</summary>
    public RoomRun Room { get; private set; }

    /// <summary>Gets which picture of the hero shows in the room.</summary>
    public HeroAnimator Hero { get; private set; }

    /// <summary>Gets which pictures of everything else show.</summary>
    public RoomAnimator Pieces { get; private set; }

    /// <summary>Gets which part of the level the picture shows.</summary>
    public LevelView View { get; private set; }

    /// <summary>Gets the dust, earth and sparks.</summary>
    public RoomEffects Effects { get; private set; }

    /// <summary>Gets what the music should fit to.</summary>
    public MoodChooser Moods { get; private set; }

    /// <summary>Gets what plays the song. It exists only after loading.</summary>
    public MusicPlayer Music => GetPainters().Music;

    /// <summary>Gets whether the level moved on in the last step. Behind most menus it stands still.</summary>
    public bool IsLevelMoving { get; private set; }

    /// <summary>Gets the screen that shows each animation, or null while the game is played.</summary>
    public AnimationViewer? AnimationViewer { get; private set; }

    /// <summary>Gets what happened when the data files were read again, for a short time.</summary>
    public Notice? Notice { get; private set; }

    protected override void Load(GameDevices gameDevices)
    {
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        SpriteSheet plainSquare = new(gameDevices.Graphics.CreateTexture(whitePixel), pixelsPerUnit: 1f);

        devices = new Devices(gameDevices.Window, gameDevices.Graphics, gameDevices.Mixer, plainSquare);
        painters = CreatePainters(devices, files);
        ApplyVolumes();
        gameDevices.Window.IsFullScreen = Flow.Settings.Current.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            GetDevices().Window.ShowLicenses();
        }

        Notice = Notice?.Step();

        if (!isExported)
        {
            UseDevelopmentKeys(input);
        }

        if (AnimationViewer is null)
        {
            Play(input);
        }
        else
        {
            IsLevelMoving = false;
            UseAnimationScreen(AnimationViewer, input);
        }
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();

        if (AnimationViewer is null)
        {
            DrawGame(frame, loaded);
        }
        else
        {
            frame.Clear(loaded.AnimationScreen.Background);
            loaded.AnimationScreen.Draw(frame, AnimationViewer);
        }

        if (Notice is not null)
        {
            loaded.Texts.DrawNotice(frame, Notice);
        }
        else if (AnimationViewer is not null)
        {
            string title = loaded.AnimationScreen.GetTitle(AnimationViewer);
            loaded.Texts.DrawHelp(frame, $"{title}\n{files.Look.AnimationScreen.Help}");
        }
        else if (Flow.Menu is null)
        {
            loaded.Texts.DrawHelp(frame);
        }
    }

    protected override void ReportState(GameState state)
    {
        ReportScreen(state);
        PlatformerCharacter character = Room.Character;
        state.Add("room", Room.Level.Name);
        state.Add("feet", character.Feet);
        state.Add("speed", character.Speed);
        state.Add("isOnGround", character.IsOnGround);
        state.Add("facesRight", character.FacesRight);
        state.Add("camera", View.Center);
        ReportAnimation(state.AddGroup("animation"), Hero.Player);
        RoomReport.Add(state, Room);
        state.Add("effects", Effects.Count);
        Music.ReportState(state.AddGroup("music"));

        if (AnimationViewer is not null)
        {
            ReportAnimation(state.AddGroup("animationScreen"), AnimationViewer.Player);
        }

        state.Add("notice", Notice?.Text);
    }

    private void ReportScreen(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        state.Add("selectedMenuText", Flow.Menu?.SelectedItem.Text);
        state.Add("note", Flow.GetNote());
        Flow.Settings.Current.ReportState(state.AddGroup("settings"));
        state.AddList("levels", files.GetLevelSummaries().Take(files.PlayerLevelCount).Index(), (group, level) =>
        {
            FinishedLevel? finished = Flow.FindFinished(level.Index);
            group.Add("name", level.Item.Name);
            group.Add("isOpen", Flow.IsOpen(level.Index));
            group.Add("isFinished", finished is not null);
            group.Add("mostSeeds", finished?.MostSeeds ?? 0);
            group.Add("hasGoldenEgg", finished?.HasGoldenEgg ?? false);
        });
    }

    private static void ReportAnimation(GameState state, AnimationPlayer player)
    {
        state.Add("name", player.Animation.Name);
        state.Add("frame", player.Frame);
        state.Add("moments", string.Join(", ", player.Moments));
    }

    /// <summary>These are only for tuning. The data of an exported game never changes.</summary>
    private void UseDevelopmentKeys(InputState input)
    {
        if (input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        if (input.WasPressed("show-animations"))
        {
            AnimationViewer = AnimationViewer is null ? CreateAnimationViewer(HeroAnimation.Stand) : null;
        }

        if (input.WasPressed("next-level"))
        {
            Flow.StartLevel((Flow.LevelIndex + 1) % files.Levels.Count);
            SetUpLevel();
        }
    }

    private void Play(InputState input)
    {
        PlayerSettings settingsBefore = Flow.Settings.Current;
        bool wasRunning = Flow.IsLevelRunning;
        Flow.Step(MenuInput.Read(input), input.WasPressed("restart"));
        ApplySettings(settingsBefore);
        IsLevelMoving = false;

        // A button that leads from a menu into the level must not also do something there, and the other way around.
        if (Flow.HasStartedLevel)
        {
            SetUpLevel();
        }
        else if (wasRunning && Flow.IsLevelRunning)
        {
            StepLevel(input);
        }

        SoundPlayer sounds = GetPainters().Sounds;
        sounds.PlayMenu(Flow.HasMovedInMenu, Flow.HasChosenInMenu);

        if (IsLevelMoving)
        {
            sounds.PlayRoom(Room, Hero.Player);
        }

        StepMusic();

        if (Flow.AreLicensesRequested)
        {
            GetDevices().Window.ShowLicenses();
        }

        if (Flow.IsQuitRequested)
        {
            GetDevices().Window.Close();
        }
    }

    private void StepMusic()
    {
        if (Flow.Screen is GameScreen.Title or GameScreen.Levels)
        {
            // Whatever happened in the last level is over.
            Moods.Reset();
        }
        else if (IsLevelMoving)
        {
            Moods.Step(Room);
        }

        Music.Step(Moods.Mood, IsLevelMoving ? Room.Events : null, isBehindMenu: !Flow.IsLevelRunning);
    }

    private void StepLevel(InputState input)
    {
        float direction = input.GetStrength("move-right") - input.GetStrength("move-left");
        CharacterInput movement = new(
            direction,
            IsJumpPressed: input.WasPressed("jump"),
            IsJumpHeld: input.IsDown("jump"),
            Down: input.GetStrength("move-down"));

        bool wasFinished = Room.IsFinished;
        Room.Step(new HeroInput(movement, IsDigPressed: input.WasPressed("dig"), IsDigHeld: input.IsDown("dig")));
        Hero.Step(Room.Character, Room.IsFinished ? 0f : direction, Room.StartedAction, Room.IsHeld);
        Pieces.Step();
        View.Step(input.ScreenSize);
        Effects.Step(Room, Hero.Player);
        IsLevelMoving = true;

        if (Room.IsFinished && !wasFinished)
        {
            Flow.FinishLevel(Room.Collectables.SeedCount, Room.Collectables.HasGoldenEgg);
        }
    }

    private void DrawGame(Frame frame, Painters loaded)
    {
        // Behind a menu everything would tremble between the last two steps.
        float blend = IsLevelMoving ? frame.Blend : 1f;
        Camera camera = View.GetCamera(blend, frame.ScreenSize);
        frame.UseCamera(camera);
        frame.Clear(loaded.Background.Air);
        loaded.Background.Draw(frame, camera);
        loaded.Room.Draw(frame, camera, Room.Level, Room.Map);
        loaded.Pieces.Draw(frame, camera, Room, Pieces, blend);
        loaded.Hero.Draw(frame, Room.Character, Hero.Player, Room.Health.SafeStepsLeft, blend);
        Effects.Draw(frame, GetDevices().PlainSquare, blend);

        if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.Menus.Draw(frame, menu, Flow.GetNote());
            loaded.Menus.DrawProblem(frame, playerFiles.Problem, files.Menus.PlayerFiles);
        }
        else
        {
            loaded.Texts.DrawStatus(frame, loaded.Status.GetContent(Room));
        }
    }

    private static void UseAnimationScreen(AnimationViewer viewer, InputState input)
    {
        if (input.WasPressed("move-right"))
        {
            viewer.Choose(1);
        }

        if (input.WasPressed("move-left"))
        {
            viewer.Choose(-1);
        }

        if (input.WasPressed("next-frame"))
        {
            viewer.MoveByFrame(1);
        }

        if (input.WasPressed("previous-frame"))
        {
            viewer.MoveByFrame(-1);
        }

        if (input.WasPressed("move-down"))
        {
            viewer.ChangeSpeed();
        }

        if (input.WasPressed("jump"))
        {
            viewer.TogglePause();
        }

        viewer.Step();
    }

    /// <summary>Puts the hero at the start of the level that the screens have chosen.</summary>
    [MemberNotNull(nameof(Room), nameof(Hero), nameof(Pieces), nameof(View), nameof(Moods))]
    private void SetUpLevel()
    {
        Room = new RoomRun(files.Levels[Flow.LevelIndex], files.Rules, stepsPerSecond);
        Hero = new HeroAnimator(files.Hero.Sheet.Animations, files.Hero.Rules, Room.Character, stepsPerSecond);
        Pieces = new RoomAnimator(Room, files, stepsPerSecond);
        View = new LevelView(files.Look.View, files.Camera, Room, stepsPerSecond);
        Moods = new MoodChooser(files.Music, stepsPerSecond);
        Effects.Clear();
    }

    private RoomEffects CreateEffects(RoomFiles from)
    {
        return new RoomEffects(from.Effects, stepsPerSecond, from.Tiles.Entry.PixelsPerTile);
    }

    /// <param name="animation">The animation that shows first. When it is not there any more, another one does.</param>
    private AnimationViewer CreateAnimationViewer(string animation)
    {
        AnimationScreenLook look = files.Look.AnimationScreen;
        int stepsAfterEnd = (int)MathF.Round(look.SecondsAfterEnd * stepsPerSecond);
        AnimationViewer viewer = new(files.Hero.Sheet.Animations, look.Slownesses, stepsPerSecond, stepsAfterEnd);
        viewer.Choose(animation);
        return viewer;
    }

    private Painters CreatePainters(Devices loaded, RoomFiles newFiles)
    {
        // The fonts and sounds come first, because they can fail. A font stays when it is still the same one.
        string fontName = newFiles.Look.Texts.Font;
        Font font = painters is not null && fontName == files.Look.Texts.Font ? painters.Font : Font.Load(data, fontName, loaded.Graphics);
        string menuFontName = newFiles.Menus.Style.Font;
        Font menuFont = menuFontName == fontName ? font : Font.Load(data, menuFontName, loaded.Graphics);
        CheckMenuTexts(newFiles, menuFont);
        SoundPlayer sounds = new(data, newFiles.Sounds, loaded.Mixer, stepsPerSecond);
        MusicPlayer music = new(data, newFiles.Music, loaded.Mixer);

        AnimationPicture heroPicture = new(newFiles.Hero.Sheet.Entry, newFiles.Hero.Sheet.Picture, loaded.Graphics);

        return new Painters(
            new BackgroundPainter(newFiles.Background, newFiles.Tiles.Entry.PixelsPerTile, loaded.Graphics),
            new RoomPainter(newFiles.Tiles, newFiles.Look.Decorations, loaded.Graphics),
            new PiecePainter(newFiles, loaded.Graphics),
            heroPicture,
            new HeroPainter(heroPicture, newFiles.Look.SafeTime, stepsPerSecond),
            new AnimationScreenPainter(newFiles.Look.AnimationScreen, heroPicture, loaded.PlainSquare, newFiles.Look.View),
            new TextPainter(newFiles.Look.Texts, newFiles.Look.View, font, loaded.PlainSquare, isExported),
            new StatusLine(newFiles.Look.Texts),
            new MenuPainter(newFiles.Menus.Style, menuFont, loaded.Graphics),
            sounds,
            music,
            font);
    }

    /// <summary>A character that the font does not have would be an error only when it is drawn, long after the start.</summary>
    private static void CheckMenuTexts(RoomFiles newFiles, Font menuFont)
    {
        MenusFile menus = newFiles.Menus;
        IEnumerable<(string File, string Text)> texts = menus.Screens.All
            .SelectMany(screen => screen.Items.Select(item => item.Text).Append(screen.Heading).Append(screen.Note ?? ""))
            .Concat([
                menus.Style.On, menus.Style.Off, menus.OpenLevel, menus.FinishedLevel, menus.LockedLevel, menus.LockedNote,
                menus.GoldenEggFound, menus.GoldenEggMissing, menus.PlayerFiles.Unreadable, menus.PlayerFiles.NotSaved,
            ])
            .Select(text => (MenusFile.FileName, text))
            .Concat(newFiles.Levels.Select((level, index) => (newFiles.LevelFileNames[index], level.Name)));

        foreach ((string file, string text) in texts)
        {
            if (!menuFont.CanDraw(text))
            {
                throw DataMistake.In(
                    file, $"The font does not have all characters of \"{text}\". Use only those on a US keyboard, without accents.");
            }
        }
    }

    /// <summary>Uses the data files as they are now. With a mistake in them, the game goes on with what it had.</summary>
    private void ReadDataAgain()
    {
        try
        {
            RoomFiles newFiles = RoomFiles.Read(data, stepsPerSecond, withTestLevels: true);
            Painters newPainters = CreatePainters(GetDevices(), newFiles);

            Painters oldPainters = GetPainters();
            oldPainters.Background.Dispose();
            oldPainters.Room.Dispose();
            oldPainters.Pieces.Dispose();
            oldPainters.HeroPicture.Dispose();
            painters = newPainters;
            files = newFiles;

            Effects = CreateEffects(files);
            Flow.UseData(files.Menus, files.GetLevelSummaries(), files.PlayerLevelCount);
            SetUpLevel();
            AnimationViewer = AnimationViewer is null ? null : CreateAnimationViewer(AnimationViewer.Name);

            int noticeSteps = (int)MathF.Ceiling(files.Look.Texts.NoticeSeconds * stepsPerSecond);
            Notice = new Notice(files.Look.Texts.DataWasReadAgain, IsMistake: false, noticeSteps);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Notice = new Notice(exception.Message, IsMistake: true);
        }
    }

    private void ApplyVolumes()
    {
        PlayerSettings settings = Flow.Settings.Current;
        SoundMixer mixer = GetDevices().Mixer;
        mixer.MusicVolume = settings.MusicLoudness;
        mixer.EffectsVolume = settings.EffectsLoudness;
    }

    /// <summary>The volumes count at once. The window changes only when the player switches it, because it may refuse.</summary>
    private void ApplySettings(PlayerSettings before)
    {
        ApplyVolumes();

        if (Flow.Settings.Current.IsFullScreen != before.IsFullScreen)
        {
            GetDevices().Window.IsFullScreen = Flow.Settings.Current.IsFullScreen;
        }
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
    private sealed record Devices(GameWindow Window, GraphicsDevice Graphics, SoundMixer Mixer, SpriteSheet PlainSquare);

    /// <summary>What shows and sounds, which depends on the data files, so it is made again when they are read again.</summary>
    private sealed record Painters(
        BackgroundPainter Background,
        RoomPainter Room,
        PiecePainter Pieces,
        AnimationPicture HeroPicture,
        HeroPainter Hero,
        AnimationScreenPainter AnimationScreen,
        TextPainter Texts,
        StatusLine Status,
        MenuPainter Menus,
        SoundPlayer Sounds,
        MusicPlayer Music,
        Font Font);
}
