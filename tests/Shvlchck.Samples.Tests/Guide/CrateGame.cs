using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>A turning crate and a ball behind a flat sprite.</summary>
internal sealed class CrateGame(GameStart start) : Game
{
    private const float RadiansPerSecond = 0.5f;

    private readonly Camera camera = new()
    {
        View = CameraView.Perspective,
        Rotation = Quaternion.CreateFromYawPitchRoll(yaw: -0.35f, pitch: -0.3f, roll: 0f),
    };

    private Texture? picture;
    private Mesh? crate;
    private Mesh? ball;
    private float turn;
    private float previousTurn;

    protected override void Load(GameDevices devices)
    {
        picture = devices.Graphics.CreateTexture(Image.Load(start.Data, "art/parts.png"));
        crate = devices.Graphics.CreateMesh(MeshData.CreateBox(new Vector3(3f)));
        ball = devices.Graphics.CreateMesh(MeshData.CreateBall(radius: 0.5f));
    }

    protected override void Update(StepTime time, InputState input)
    {
        previousTurn = turn;
        turn += RadiansPerSecond * time.StepSeconds;
    }

    protected override void Draw(Frame frame)
    {
        float smoothTurn = float.Lerp(previousTurn, turn, frame.Blend);
        frame.UseCamera(camera);
        frame.Draw(new MeshInstance(crate!, picture!) { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, smoothTurn) });
        frame.Draw(new MeshInstance(ball!, picture!) { Position = new Vector3(3f, 2f, 0f) });

        // A higher Z is nearer to the viewer. What is nearer covers what is behind it, like in the real world.
        frame.Draw(new Sprite(new SpriteSheet(picture!, pixelsPerUnit: 100f))
        {
            Region = new PixelRegion(4, 4, 120, 120),
            Position = new Vector3(0f, -1f, 3f),
        });
    }
}
