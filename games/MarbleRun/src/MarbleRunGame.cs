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

/// <summary>Roll a marble over a course that is seen from above. So far there is one test course without a finish.</summary>
internal sealed class MarbleRunGame : Game
{
    private const string CourseName = "courses/test-course.json";

    private readonly LookFile look;
    private readonly Course course;
    private readonly FollowCamera camera;
    private readonly Image sceneryImage;
    private readonly Light light;

    private GameWindow? window;
    private Texture? white;
    private Texture? marblePattern;
    private Texture? loosePattern;
    private Mesh? courseMesh;
    private Mesh? marbleMesh;
    private Mesh[] platformMeshes = [];
    private Mesh[] looseMeshes = [];
    private Sprite[] scenery = [];

    public MarbleRunGame(GameStart start)
    {
        look = start.Data.Read(LookFile.FileName, LookFile.Format);
        light = CourseLight.Create(look.Light);
        sceneryImage = Image.Load(start.Data, look.Scenery.Picture);
        course = Course.Load(start.Data, CourseName);
        Run = new CourseRun(course, start.Data.Read(FeelFile.FileName, FeelFile.Format));
        camera = new FollowCamera(start.Data.Read(CameraFile.FileName, CameraFile.Format), Run.Marble.Position);
    }

    public CourseRun Run { get; }

    protected override void Load(GameDevices devices)
    {
        window = devices.Window;
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        white = devices.Graphics.CreateTexture(whitePixel);
        marblePattern = devices.Graphics.CreateTexture(MarblePattern.Create(look.Marble));
        loosePattern = devices.Graphics.CreateTexture(MarblePattern.Create(look.LooseMarbles));
        courseMesh = devices.Graphics.CreateMesh(
            CourseMesh.Create([.. course.Faces, .. course.Bumpers.SelectMany(bumper => bumper.Faces)], look));
        marbleMesh = devices.Graphics.CreateMesh(MeshData.CreateBall(Run.Marble.Radius, look.Marble.Sides));
        platformMeshes =
            [.. course.Platforms.Select(platform => devices.Graphics.CreateMesh(CourseMesh.Create(platform.Faces, look)))];
        looseMeshes =
        [
            .. Run.LooseMarbles.Select(
                marble => devices.Graphics.CreateMesh(MeshData.CreateBall(marble.Radius, look.LooseMarbles.Sides))),
        ];
        scenery = SceneryPictures.Create(
            course.Scenery, look.Scenery, devices.Graphics.CreateTexture(sceneryImage), CourseName);
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            window?.ShowLicenses();
        }

        if (input.WasPressed("restart"))
        {
            Run.Restart();
            camera.JumpTo(Run.Marble.Position);
        }

        bool hasFallen = Run.Step(ReadDirection(input), time.StepSeconds);

        if (hasFallen)
        {
            camera.JumpTo(Run.Marble.Position);
        }
        else
        {
            camera.Follow(Run.Marble.Position, time.StepSeconds);
        }
    }

    protected override void Draw(Frame frame)
    {
        if (white is null || marblePattern is null || loosePattern is null || courseMesh is null || marbleMesh is null)
        {
            throw new InvalidOperationException("The engine draws only after loading.");
        }

        frame.Clear(look.Background);
        frame.UseCamera(camera.GetCamera(frame.Blend));
        frame.UseLight(light);
        frame.Draw(new MeshInstance(courseMesh, white));

        for (int index = 0; index < platformMeshes.Length; index++)
        {
            MovingSurface platform = Run.Platforms[index];
            frame.Draw(new MeshInstance(platformMeshes[index], white)
            {
                Position = Vector3.Lerp(platform.PreviousPosition, platform.Position, frame.Blend),
            });
        }

        DrawBall(frame, Run.Marble, marbleMesh, marblePattern);

        for (int index = 0; index < looseMeshes.Length; index++)
        {
            DrawBall(frame, Run.LooseMarbles[index], looseMeshes[index], loosePattern);
        }

        foreach (Sprite sprite in scenery)
        {
            frame.Draw(sprite);
        }
    }

    protected override void ReportState(GameState state)
    {
        GameState marble = state.AddGroup("marble");
        marble.Add("position", Run.Marble.Position);
        marble.Add("velocity", Run.Marble.Velocity);
        marble.Add("speed", Run.Marble.Velocity.Length());
        marble.Add("touchesGround", Run.TouchesGround);
        state.Add("falls", Run.FallCount);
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

    private static void DrawBall(Frame frame, Ball ball, Mesh mesh, Texture pattern)
    {
        frame.Draw(new MeshInstance(mesh, pattern)
        {
            Position = Vector3.Lerp(ball.PreviousPosition, ball.Position, frame.Blend),
            Rotation = Quaternion.Slerp(ball.PreviousRotation, ball.Rotation, frame.Blend),
        });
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
        return (camera.Right * direction.X) + (camera.Up * direction.Y);
    }
}
