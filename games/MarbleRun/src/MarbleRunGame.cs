using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun.Cameras;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Drawing;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun;

/// <summary>Roll a marble to the finish of each course before the time runs out.</summary>
internal sealed class MarbleRunGame : Game
{
    private readonly GameData data;
    private readonly RulesFile rules;
    private readonly LookFile look;
    private readonly HudFile hudFile;
    private readonly Image sceneryImage;
    private readonly Light light;

    private GameWindow? window;
    private GraphicsDevice? graphics;
    private Texture? white;
    private Texture? marblePattern;
    private Texture? loosePattern;
    private Texture? sceneryPicture;
    private Mesh? marbleMesh;
    private Hud? hud;

    public MarbleRunGame(GameStart start)
    {
        data = start.Data;
        rules = data.Read(RulesFile.FileName, RulesFile.Format);
        look = data.Read(LookFile.FileName, LookFile.Format);
        hudFile = data.Read(HudFile.FileName, HudFile.Format);
        light = CourseLight.Create(look.Light);
        sceneryImage = Image.Load(data, look.Scenery.Picture);
        Series = new CourseSeries(LoadCourses(), data.Read(FeelFile.FileName, FeelFile.Format), rules);
        Camera = new FollowCamera(data.Read(CameraFile.FileName, CameraFile.Format), Run.Marble.Position);
    }

    /// <summary>Gets the courses and how far the player has come.</summary>
    public CourseSeries Series { get; }

    /// <summary>Gets the marble and everything that moves on the course that is played now.</summary>
    public CourseRun Run => Series.Attempt.Run;

    public FollowCamera Camera { get; }

    /// <summary>Gets the meshes of the course that is played now. It is null until the game has loaded.</summary>
    public CoursePicture? Picture { get; private set; }

    protected override void Load(GameDevices devices)
    {
        window = devices.Window;
        graphics = devices.Graphics;
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        white = graphics.CreateTexture(whitePixel);
        marblePattern = graphics.CreateTexture(MarblePattern.Create(look.Marble));
        loosePattern = graphics.CreateTexture(MarblePattern.Create(look.LooseMarbles));
        sceneryPicture = graphics.CreateTexture(sceneryImage);
        marbleMesh = graphics.CreateMesh(MeshData.CreateBall(Run.Marble.Radius, look.Marble.Sides));
        Font font = Font.Load(data, hudFile.Font, graphics);
        CheckText(font);
        hud = new Hud(hudFile, font);
        ShowCourse();
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            window?.ShowLicenses();
        }

        bool hasJumped = false;

        if (input.WasPressed("restart"))
        {
            Series.Restart();
            hasJumped = true;
        }

        SeriesEvent happened = Series.Step(ReadDirection(input), time.StepSeconds, input.WasPressed("continue"));

        if (happened == SeriesEvent.NewCourse)
        {
            ShowCourse();
        }

        if (hasJumped || happened != SeriesEvent.None)
        {
            Camera.JumpTo(Run.Marble.Position);
        }
        else
        {
            Camera.Follow(Run.Marble.Position, time.StepSeconds);
        }
    }

    protected override void Draw(Frame frame)
    {
        if (white is null || marblePattern is null || loosePattern is null || marbleMesh is null || Picture is null || hud is null)
        {
            throw new InvalidOperationException("The engine draws only after loading.");
        }

        frame.Clear(look.Background);
        frame.UseCamera(Camera.GetCamera(frame.Blend));
        frame.UseLight(light);
        Picture.Draw(frame, Series.Attempt, white, loosePattern);
        CoursePicture.DrawBall(frame, Run.Marble, marbleMesh, marblePattern);
        hud.Draw(frame, Series);
    }

    protected override void ReportState(GameState state)
    {
        CourseAttempt attempt = Series.Attempt;
        GameState course = state.AddGroup("course");
        course.Add("number", Series.Index + 1);
        course.Add("count", Series.Count);
        course.Add("name", attempt.Course.Name);
        state.Add("state", attempt.State);
        state.Add("allFinished", Series.IsAllFinished);
        state.Add("secondsLeft", (float)attempt.SecondsLeft);
        state.Add("secondsUntilNextCourse", (float)(Series.SecondsUntilNextCourse ?? 0d));
        ScreenMessage message = ScreenText.GetMessage(Series, hudFile);
        state.Add("message", string.Join(" ", new[] { message.Title, message.Hint }.Where(line => line is not null)));

        GameState marble = state.AddGroup("marble");
        marble.Add("position", Run.Marble.Position);
        marble.Add("velocity", Run.Marble.Velocity);
        marble.Add("speed", Run.Marble.Velocity.Length());
        marble.Add("touchesGround", Run.TouchesGround);
        state.Add("falls", Run.FallCount);
        state.Add("checkpointsReached", attempt.CheckpointsReached);
        state.Add("returnPlace", attempt.ReturnPlace);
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
    private void CheckText(Font font)
    {
        HudWords words = hudFile.Words;
        string[] texts =
        [
            words.Ready, words.Checkpoint, words.Finished, words.NextCourse, words.AllFinished, words.BeginAgain, words.Lost,
            words.TryAgain,
        ];
        ThrowIfCannotDraw(font, HudFile.FileName, texts);

        foreach (string fileName in rules.Courses)
        {
            ThrowIfCannotDraw(font, fileName, data.Read(fileName, CourseFile.Format).Name);
        }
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

    /// <summary>Makes the meshes of the course that is played now, after it frees those of the last one.</summary>
    private void ShowCourse()
    {
        Picture?.Dispose();
        Picture = new CoursePicture(
            graphics!, Series.Attempt, look, sceneryPicture!, rules.Courses[Series.Index]);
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
