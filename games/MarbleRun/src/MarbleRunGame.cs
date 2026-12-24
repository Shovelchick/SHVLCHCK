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

    private GameWindow? window;
    private Texture? white;
    private Texture? marblePattern;
    private Mesh? courseMesh;
    private Mesh? marbleMesh;

    public MarbleRunGame(GameStart start)
    {
        look = start.Data.Read(LookFile.FileName, LookFile.Format);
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
        courseMesh = devices.Graphics.CreateMesh(CourseMesh.Create(course.Faces, look));
        marbleMesh = devices.Graphics.CreateMesh(MeshData.CreateBall(Run.Marble.Radius, look.Marble.Sides));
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
            Run.ReturnToStart();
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
        if (white is null || marblePattern is null || courseMesh is null || marbleMesh is null)
        {
            throw new InvalidOperationException("The engine draws only after loading.");
        }

        Ball marble = Run.Marble;
        frame.Clear(look.Background);
        frame.UseCamera(camera.GetCamera(frame.Blend));
        frame.Draw(new MeshInstance(courseMesh, white));
        frame.Draw(new MeshInstance(marbleMesh, marblePattern)
        {
            Position = Vector3.Lerp(marble.PreviousPosition, marble.Position, frame.Blend),
            Rotation = Quaternion.Slerp(marble.PreviousRotation, marble.Rotation, frame.Blend),
        });
    }

    protected override void ReportState(GameState state)
    {
        GameState marble = state.AddGroup("marble");
        marble.Add("position", Run.Marble.Position);
        marble.Add("velocity", Run.Marble.Velocity);
        marble.Add("speed", Run.Marble.Velocity.Length());
        marble.Add("touchesGround", Run.TouchesGround);
        state.Add("falls", Run.FallCount);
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
