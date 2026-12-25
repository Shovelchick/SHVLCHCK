using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Shows a <see cref="BallWorld"/> with a camera that follows the ball.</summary>
internal sealed class BallGame : Game
{
    private readonly Light sun = new() { Direction = new Vector3(0.5f, -1f, -0.3f), Strength = 0.8f, AmbientStrength = 0.25f };

    private readonly FollowCamera camera = new(
        new FollowCameraSettings
        {
            DegreesDown = 35f,
            DegreesAround = 0f,
            Distance = 20f,
            DegreesOfView = 40f,
            SecondsBehind = 0.15f,
            SecondsBehindInHeight = 0.4f,
        },
        target: Vector3.Zero);

    private Texture? white;
    private Texture? stripes;
    private Mesh? ground;
    private Mesh? platform;
    private Mesh? ball;

    public BallWorld World { get; } = new();

    protected override void Load(GameDevices devices)
    {
        white = devices.Graphics.CreateTexture(CreatePixels(Color.White), TextureFilter.Pixelated);
        stripes = devices.Graphics.CreateTexture(
            CreatePixels(Color.White, new Color(0.9f, 0.3f, 0.2f), Color.White, new Color(0.9f, 0.3f, 0.2f)), TextureFilter.Pixelated);
        ground = devices.Graphics.CreateMesh(BallWorld.GroundShape);
        platform = devices.Graphics.CreateMesh(BallWorld.PlatformShape);
        ball = devices.Graphics.CreateMesh(MeshData.CreateBall(World.Ball.Radius));
    }

    protected override void Update(StepTime time, InputState input)
    {
        float right = input.GetStrength("move-right") - input.GetStrength("move-left");
        World.Step(camera.RightOnScreen * right, time.StepSeconds);
        camera.Follow(World.Ball.Position, time.StepSeconds);
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(new Color(0.1f, 0.1f, 0.2f));
        frame.UseCamera(camera.GetCamera(frame.Blend));
        frame.UseLight(sun);
        frame.Draw(new MeshInstance(ground!, white!) { Tint = new Color(0.4f, 0.6f, 0.5f) });
        frame.Draw(new MeshInstance(platform!, white!)
        {
            Position = Vector3.Lerp(World.Platform.PreviousPosition, World.Platform.Position, frame.Blend),
        });
        frame.Draw(new MeshInstance(ball!, stripes!)
        {
            Position = Vector3.Lerp(World.Ball.PreviousPosition, World.Ball.Position, frame.Blend),
            Rotation = Quaternion.Slerp(World.Ball.PreviousRotation, World.Ball.Rotation, frame.Blend),
        });
    }

    protected override void ReportState(GameState state)
    {
        state.Add("ball", World.Ball.Position);
        state.Add("goalCount", World.GoalCount);
    }

    /// <summary>Makes a picture that is one pixel high.</summary>
    private static Image CreatePixels(params Color[] colors)
    {
        Image image = new(colors.Length, 1);

        for (int x = 0; x < colors.Length; x++)
        {
            image.SetPixel(x, 0, colors[x]);
        }

        return image;
    }
}
