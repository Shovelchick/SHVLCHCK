using System.Diagnostics.CodeAnalysis;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework;

/// <summary>Someone runs and jumps through level after level. This class connects the level to the player and the picture.</summary>
internal sealed class SpadeworkGame : Game
{
    private readonly GameData data;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private RoomFiles files;
    private int levelIndex;
    private int stepsSinceFinished;
    private Devices? devices;
    private Painters? painters;

    public SpadeworkGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        stepsPerSecond = data.ReadGameFile().StepsPerSecond;
        files = RoomFiles.Read(data, stepsPerSecond, withTestLevels: !isExported);
        StartLevel();
    }

    public RoomRun Room { get; private set; }

    /// <summary>Gets whether the level is the last one that players go through.</summary>
    public bool IsLastLevel => levelIndex == files.PlayerLevelCount - 1;

    /// <summary>Gets which picture of the hero shows in the room.</summary>
    public HeroAnimator Hero { get; private set; }

    /// <summary>Gets which pictures of everything else show.</summary>
    public RoomAnimator Pieces { get; private set; }

    /// <summary>Gets which part of the level the picture shows.</summary>
    public LevelView View { get; private set; }

    /// <summary>Gets the screen that shows each animation, or null while the room is played.</summary>
    public AnimationViewer? AnimationViewer { get; private set; }

    /// <summary>Gets what happened when the data files were read again, for a short time.</summary>
    public Notice? Notice { get; private set; }

    protected override void Load(GameDevices gameDevices)
    {
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        SpriteSheet plainSquare = new(gameDevices.Graphics.CreateTexture(whitePixel), pixelsPerUnit: 1f);

        devices = new Devices(gameDevices.Window, gameDevices.Graphics, plainSquare);
        painters = CreatePainters(devices, files);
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
            PlayRoom(input);
        }
        else
        {
            UseAnimationScreen(AnimationViewer, input);
        }
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();

        if (AnimationViewer is null)
        {
            Camera camera = View.GetCamera(frame.Blend, frame.ScreenSize);
            frame.UseCamera(camera);
            frame.Clear(loaded.Background.Air);
            loaded.Background.Draw(frame, camera);
            loaded.Room.Draw(frame, camera, Room.Level, Room.Map);
            loaded.Pieces.Draw(frame, camera, Room, Pieces);
            loaded.Hero.Draw(frame, Room.Character, Hero.Player, Room.Health.SafeStepsLeft);
            loaded.Texts.DrawStatus(frame, loaded.Status.GetContent(Room, IsLastLevel));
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
        else
        {
            loaded.Texts.DrawHelp(frame);
        }
    }

    protected override void ReportState(GameState state)
    {
        PlatformerCharacter character = Room.Character;
        state.Add("room", Room.Level.Name);
        state.Add("feet", character.Feet);
        state.Add("speed", character.Speed);
        state.Add("isOnGround", character.IsOnGround);
        state.Add("facesRight", character.FacesRight);
        state.Add("camera", View.Center);
        ReportAnimation(state.AddGroup("animation"), Hero.Player);
        RoomReport.Add(state, Room);

        if (AnimationViewer is not null)
        {
            ReportAnimation(state.AddGroup("animationScreen"), AnimationViewer.Player);
        }

        state.Add("notice", Notice?.Text);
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
            levelIndex = (levelIndex + 1) % files.Levels.Count;
            StartLevel();
        }
    }

    private void PlayRoom(InputState input)
    {
        if (Room.IsFinished)
        {
            stepsSinceFinished++;
        }

        if (input.WasPressed("restart"))
        {
            StartLevel();
        }
        else if (CanGoOn() && input.WasPressed("jump"))
        {
            levelIndex = FindLevelAfterThis();
            StartLevel();

            // The press that leads on must not also be a jump in the new level.
            return;
        }

        float direction = input.GetStrength("move-right") - input.GetStrength("move-left");
        CharacterInput movement = new(
            direction,
            IsJumpPressed: input.WasPressed("jump"),
            IsJumpHeld: input.IsDown("jump"),
            Down: input.GetStrength("move-down"));

        Room.Step(new HeroInput(movement, IsDigPressed: input.WasPressed("dig"), IsDigHeld: input.IsDown("dig")));
        Hero.Step(Room.Character, Room.IsFinished ? 0f : direction, Room.StartedAction, Room.IsHeld);
        Pieces.Step();
        View.Step(input.ScreenSize);
    }

    /// <summary>A jump that was pressed just as she reached the exit must not skip past what the screen says.</summary>
    private bool CanGoOn()
    {
        return Room.IsFinished && stepsSinceFinished > MathF.Round(files.Look.Texts.SecondsBeforeGoingOn * stepsPerSecond);
    }

    /// <summary>After the last level of the players, and after a level for trying things out, the first one comes again.</summary>
    private int FindLevelAfterThis()
    {
        return levelIndex + 1 < files.PlayerLevelCount ? levelIndex + 1 : 0;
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

    /// <summary>Puts the hero at the start of the chosen level.</summary>
    [MemberNotNull(nameof(Room), nameof(Hero), nameof(Pieces), nameof(View))]
    private void StartLevel()
    {
        stepsSinceFinished = 0;
        Room = new RoomRun(files.Levels[levelIndex], files.Rules, stepsPerSecond);
        Hero = new HeroAnimator(files.Hero.Sheet.Animations, files.Hero.Rules, Room.Character, stepsPerSecond);
        Pieces = new RoomAnimator(Room, files, stepsPerSecond);
        View = new LevelView(files.Look.View, files.Camera, Room, stepsPerSecond);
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
        // The font comes first, because it is the only one that can fail. It stays when it is still the same one.
        string fontName = newFiles.Look.Texts.Font;
        Font font = painters is not null && fontName == files.Look.Texts.Font ? painters.Font : Font.Load(data, fontName, loaded.Graphics);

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
            font);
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

            // The list of levels can be shorter now.
            levelIndex = Math.Min(levelIndex, files.Levels.Count - 1);
            StartLevel();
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

    /// <summary>What depends on the data files, so it is made again when they are read again.</summary>
    private sealed record Painters(
        BackgroundPainter Background,
        RoomPainter Room,
        PiecePainter Pieces,
        AnimationPicture HeroPicture,
        HeroPainter Hero,
        AnimationScreenPainter AnimationScreen,
        TextPainter Texts,
        StatusLine Status,
        Font Font);
}
