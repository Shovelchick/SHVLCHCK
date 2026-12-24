using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun.Cameras;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Drawing;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.Games.MarbleRun.Playback;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.MarbleRun;

/// <summary>Roll a marble to the finish of each course before the time runs out.</summary>
internal sealed class MarbleRunGame : Game
{
    private readonly GameData data;
    private readonly RulesFile rules;
    private readonly LookFile look;
    private readonly HudFile hudFile;
    private readonly MenusFile menus;
    private readonly SoundsFile soundsFile;
    private readonly SafePlayerFiles playerFiles;
    private readonly Image sceneryImage;
    private readonly Image effectsImage;
    private readonly CourseEffects effects;
    private readonly Light light;

    private GameDevices? devices;
    private Texture? white;
    private Texture? marblePattern;
    private Texture? loosePattern;
    private Texture? sceneryPicture;
    private SpriteSheet? effectsSheet;
    private Mesh? marbleMesh;
    private Hud? hud;
    private MenuPainter? menuPainter;
    private SoundPlayer? sounds;

    public MarbleRunGame(GameStart start)
    {
        data = start.Data;
        rules = data.Read(RulesFile.FileName, RulesFile.Format);
        look = data.Read(LookFile.FileName, LookFile.Format);
        hudFile = data.Read(HudFile.FileName, HudFile.Format);
        menus = data.Read(MenusFile.FileName, MenusFile.Format);
        soundsFile = data.Read(SoundsFile.FileName, SoundsFile.Format);
        soundsFile.ThrowIfWrong();
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        light = CourseLight.Create(look.Light);
        sceneryImage = Image.Load(data, look.Scenery.Picture);
        EffectsFile effectsFile = data.Read(EffectsFile.FileName, EffectsFile.Format);
        effectsImage = Image.Load(data, effectsFile.Picture);
        effects = new CourseEffects(effectsFile);
        CourseSeries series = new(LoadCourses(), data.Read(FeelFile.FileName, FeelFile.Format), rules);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(series, menus, rules, settings, new BestTimes(playerFiles));
        Camera = new FollowCamera(data.Read(CameraFile.FileName, CameraFile.Format), Run.Marble.Position);
    }

    /// <summary>Gets the screens that lead through the game.</summary>
    public GameFlow Flow { get; }

    /// <summary>Gets the courses and how far the player has come.</summary>
    public CourseSeries Series => Flow.Series;

    /// <summary>Gets the marble and everything that moves on the course that is played now.</summary>
    public CourseRun Run => Series.Attempt.Run;

    public FollowCamera Camera { get; }

    /// <summary>Gets the meshes of the course that is played now. It is null until the game has loaded.</summary>
    public CoursePicture? Picture { get; private set; }

    protected override void Load(GameDevices devices)
    {
        this.devices = devices;
        GraphicsDevice graphics = devices.Graphics;
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        white = graphics.CreateTexture(whitePixel);
        marblePattern = graphics.CreateTexture(MarblePattern.Create(look.Marble));
        loosePattern = graphics.CreateTexture(MarblePattern.Create(look.LooseMarbles));
        sceneryPicture = graphics.CreateTexture(sceneryImage);

        // The size of each little picture comes from the effects file, so the scale of the sheet does not count.
        effectsSheet = new SpriteSheet(graphics.CreateTexture(effectsImage), pixelsPerUnit: 1f);
        marbleMesh = graphics.CreateMesh(MeshData.CreateBall(Run.Marble.Radius, look.Marble.Sides));
        Font font = Font.Load(data, hudFile.Font, graphics);
        Font menuFont = Font.Load(data, menus.Style.Font, graphics);
        CheckText(font, menuFont);
        hud = new Hud(hudFile, font);
        menuPainter = new MenuPainter(menus.Style, menuFont, graphics);
        sounds = new SoundPlayer(data, soundsFile, devices.Mixer, hudFile.WarningSeconds);
        devices.Window.IsFullScreen = Flow.Settings.Current.IsFullScreen;
        ShowCourse();
    }

    protected override void Update(StepTime time, InputState input)
    {
        PlayerSettings settingsBefore = Flow.Settings.Current;
        Flow.Step(ReadDirection(input), input.WasPressed("restart"), MenuInput.Read(input), time.StepSeconds);
        ApplySettings(settingsBefore);
        sounds!.Step(Flow, Camera.Right, time.StepSeconds);
        effects.Step(Flow, time.StepSeconds);

        if (Flow.HasNewCourse)
        {
            ShowCourse();
        }

        if (Flow.HasJumped)
        {
            Camera.JumpTo(Run.Marble.Position);
        }
        else if (Flow.IsMoving)
        {
            Camera.Follow(Run.Marble.Position, time.StepSeconds);
        }

        if (Flow.AreLicensesRequested)
        {
            devices!.Window.ShowLicenses();
        }

        if (Flow.IsQuitRequested)
        {
            devices!.Window.Close();
        }
    }

    protected override void Draw(Frame frame)
    {
        if (white is null || marblePattern is null || loosePattern is null || marbleMesh is null || Picture is null || hud is null
            || menuPainter is null || effectsSheet is null)
        {
            throw new InvalidOperationException("The engine draws only after loading.");
        }

        // Everything would tremble between the last two steps while it stands still behind a menu.
        float blend = Flow.IsMoving ? frame.Blend : 1f;
        frame.Clear(look.Background);
        frame.UseCamera(Camera.GetCamera(blend));
        frame.UseLight(light);
        Picture.Draw(frame, Series.Attempt, white, loosePattern, blend);
        CoursePicture.DrawBall(frame, Run.Marble, marbleMesh, marblePattern, blend);
        effects.Draw(frame, effectsSheet, blend);

        if (Flow.Menu is Menu<MenuAction> menu)
        {
            menuPainter.Draw(frame, menu, Flow.GetNote());
            menuPainter.DrawProblem(frame, playerFiles.Problem, menus.PlayerFiles);
        }
        else
        {
            hud.Draw(frame, Series);
        }
    }

    protected override void ReportState(GameState state)
    {
        CourseAttempt attempt = Series.Attempt;
        ReportScreen(state);
        GameState course = state.AddGroup("course");
        course.Add("number", Series.Index + 1);
        course.Add("count", Series.Count);
        course.Add("name", attempt.Course.Name);
        state.Add("state", attempt.State);
        state.Add("secondsLeft", (float)attempt.SecondsLeft);
        state.Add("message", Flow.Menu is null ? ScreenText.GetMessage(attempt, hudFile) : null);

        GameState marble = state.AddGroup("marble");
        marble.Add("position", Run.Marble.Position);
        marble.Add("velocity", Run.Marble.Velocity);
        marble.Add("speed", Run.Marble.Velocity.Length());
        marble.Add("touchesGround", Run.TouchesGround);
        state.Add("falls", Run.FallCount);
        state.Add("checkpointsReached", attempt.CheckpointsReached);
        state.Add("returnPlace", attempt.ReturnPlace);
        GameState rollingSound = state.AddGroup("rollingSound");
        rollingSound.Add("isPlaying", sounds?.Rolling.IsPlaying ?? false);
        rollingSound.Add("volume", sounds?.Rolling.Volume ?? 0f);
        rollingSound.Add("pitch", sounds?.Rolling.Pitch ?? 0f);
        state.Add("effects", effects.Count);
        ReportZone(state.AddGroup("finish"), attempt.Course.Finish);
        state.AddList("checkpoints", attempt.Course.Checkpoints, ReportZone);
        state.Add("pitHeight", attempt.Course.PitHeight ?? float.MinValue);
        state.AddList("bumpers", attempt.Course.Bumpers, (group, bumper) =>
        {
            group.Add("position", GetMiddle(bumper));
        });
        state.AddList("platforms", Run.Platforms, (group, platform) =>
        {
            group.Add("position", platform.Position);
            group.Add("velocity", platform.Velocity);
            group.Add("waitsForMarble", platform.MovedShare < 1f);
        });
        state.AddList("looseMarbles", Run.LooseMarbles, (group, looseMarble) =>
        {
            group.Add("position", looseMarble.Position);
            group.Add("speed", looseMarble.Velocity.Length());
        });
    }

    private void ReportScreen(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        state.Add("selectedMenuText", Flow.Menu?.SelectedItem.Text);
        state.Add("note", Flow.GetNote());
        Flow.Settings.Current.ReportState(state.AddGroup("settings"));
        state.AddList("bestTimes", Series.Courses.Index(), (group, course) =>
        {
            group.Add("course", course.Item.Name);
            group.Add("isFinished", Flow.GetBestTime(course.Index) is not null);
            group.Add("seconds", Flow.GetBestTime(course.Index) ?? 0d);
        });
    }

    private static void ReportZone(GameState group, Zone zone)
    {
        group.Add("farLeft", zone.FarLeft);
        group.Add("nearRight", zone.NearRight);
    }

    /// <summary>The middle of the post, on the ground.</summary>
    private static Vector3 GetMiddle(Bumper bumper)
    {
        Vector3[] corners = [.. bumper.Faces.SelectMany(face => new[] { face.First, face.Second, face.Third })];
        Vector3 lowest = corners.Aggregate(Vector3.Min);
        Vector3 highest = corners.Aggregate(Vector3.Max);
        return ((lowest + highest) / 2f) with { Y = lowest.Y };
    }

    private Course[] LoadCourses()
    {
        if (rules.Courses.Count == 0)
        {
            throw DataMistake.In(RulesFile.FileName, "'courses' is empty. Name at least one course, such as courses/first-roll.json.");
        }

        return
        [
            .. rules.Courses.Select(fileName =>
            {
                Course course = Course.Load(data, fileName);
                SceneryPictures.CheckKinds(course.Scenery, look.Scenery, fileName);
                return course;
            }),
        ];
    }

    /// <summary>A character that the font does not have would be an error only when it is drawn, long after the start.</summary>
    private void CheckText(Font font, Font menuFont)
    {
        ThrowIfCannotDraw(font, HudFile.FileName, hudFile.Words.Ready, hudFile.Words.Checkpoint);
        ThrowIfCannotDraw(menuFont, MenusFile.FileName, [.. GetMenuTexts()]);

        foreach (string fileName in rules.Courses)
        {
            string name = data.Read(fileName, CourseFile.Format).Name;
            ThrowIfCannotDraw(font, fileName, name);
            ThrowIfCannotDraw(menuFont, fileName, name);
        }
    }

    private IEnumerable<string> GetMenuTexts()
    {
        string[] sharedTexts =
        [
            menus.Style.On, menus.Style.Off, menus.BestTime, menus.NoBestTime, menus.NewBestTime, menus.PlayerFiles.Unreadable,
            menus.PlayerFiles.NotSaved,
        ];
        return menus.Screens.All
            .SelectMany(screen => screen.Items.Select(item => item.Text).Append(screen.Heading).Append(screen.Note ?? ""))
            .Concat(sharedTexts);
    }

    private static void ThrowIfCannotDraw(Font font, string fileName, params IReadOnlyList<string> texts)
    {
        foreach (string text in texts)
        {
            if (!font.CanDraw(text))
            {
                throw DataMistake.In(
                    fileName,
                    $"The font does not have all characters of \"{text}\". Use only those on a US keyboard, without accents.");
            }
        }
    }

    /// <summary>The volumes count at once. The window changes only when the player switches it, because it may refuse.</summary>
    private void ApplySettings(PlayerSettings before)
    {
        PlayerSettings settings = Flow.Settings.Current;
        devices!.Mixer.MusicVolume = settings.MusicLoudness;
        devices.Mixer.EffectsVolume = settings.EffectsLoudness;

        if (settings.IsFullScreen != before.IsFullScreen)
        {
            devices.Window.IsFullScreen = settings.IsFullScreen;
        }
    }

    /// <summary>Makes the meshes of the course that is played now, after it frees those of the last one.</summary>
    private void ShowCourse()
    {
        Picture?.Dispose();
        Picture = new CoursePicture(
            devices!.Graphics, Series.Attempt, look, sceneryPicture!, rules.Courses[Series.Index]);
    }

    /// <summary>Up on the stick is up on the screen, however the camera is turned.</summary>
    private Vector3 ReadDirection(InputState input)
    {
        Vector2 direction = new(
            input.GetStrength("push-right") - input.GetStrength("push-left"),
            input.GetStrength("push-up") - input.GetStrength("push-down"));

        // Two keys at once would push harder than one.
        float length = direction.Length();
        direction = length > 1f ? direction / length : direction;
        return (Camera.Right * direction.X) + (Camera.Up * direction.Y);
    }
}
