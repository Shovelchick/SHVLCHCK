using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>A lit clearing with trees. A ball floats up and down, and its shadow shows how high it is.</summary>
internal sealed class ForestGame(GameStart start) : Game
{
    private readonly Light sun = new()
    {
        // The way that the light travels: a little to the right, down, and away from the viewer.
        Direction = new Vector3(0.5f, -1f, -0.3f),
        Color = new Color(1f, 0.95f, 0.85f),
        Strength = 0.8f,
        AmbientStrength = 0.25f,
    };

    private Texture? white;
    private SpriteSheet? sprites;
    private Mesh? ground;
    private Mesh? crate;
    private Mesh? ball;
    private float height = 2f;
    private float previousHeight = 2f;
    private double seconds;

    public Camera Camera { get; } = new()
    {
        View = CameraView.Perspective,
        ViewHeight = 10f,
        Rotation = Quaternion.CreateFromYawPitchRoll(yaw: 0.4f, pitch: -0.6f, roll: 0f),
    };

    protected override void Load(GameDevices devices)
    {
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        white = devices.Graphics.CreateTexture(whitePixel);
        sprites = new SpriteSheet(devices.Graphics.CreateTexture(Image.Load(start.Data, "art/sprites.png")), pixelsPerUnit: 64f);
        ground = devices.Graphics.CreateMesh(MeshData.CreateBox(new Vector3(12f, 1f, 8f)));
        crate = devices.Graphics.CreateMesh(MeshData.CreateBox(new Vector3(1.5f)));
        ball = devices.Graphics.CreateMesh(MeshData.CreateBall(radius: 0.6f));
    }

    protected override void Update(StepTime time, InputState input)
    {
        seconds += time.StepSeconds;
        previousHeight = height;
        height = 2f + MathF.Sin((float)seconds * 2f);
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(new Color(0.55f, 0.75f, 0.9f));
        frame.UseCamera(Camera);
        frame.UseLight(sun);

        // The top of the ground is at a height of 0.
        frame.Draw(new MeshInstance(ground!, white!) { Position = new Vector3(0f, -0.5f, 0f), Tint = new Color(0.5f, 0.7f, 0.4f) });
        frame.Draw(new MeshInstance(crate!, white!) { Position = new Vector3(-2.5f, 0.75f, 1f), Tint = new Color(0.8f, 0.6f, 0.35f) });
        frame.Draw(new MeshInstance(ball!, white!)
        {
            Position = new Vector3(0.5f, float.Lerp(previousHeight, height, frame.Blend), 1f),
            Tint = new Color(0.9f, 0.3f, 0.2f),
        });

        // This one glows: it has its own color, and throws no shadow.
        frame.Draw(new MeshInstance(ball!, white!)
        {
            Position = new Vector3(3.5f, 0.6f, 2.5f),
            Tint = new Color(1f, 0.95f, 0.6f),
            IsLit = false,
        });

        DrawTree(frame, new Vector3(-4f, 0f, -2f));
        DrawTree(frame, new Vector3(3f, 0f, -1.5f));

        // This one always shows its whole picture to the camera, also from above.
        frame.Draw(new Sprite(sprites!)
        {
            Region = new PixelRegion(384, 0, 128, 128),
            Position = new Vector3(-2.5f, 2.6f, 1f),
            Size = new Vector2(1f),
            Facing = SpriteFacing.Camera,
        });
    }

    private void DrawTree(Frame frame, Vector3 placeOnGround)
    {
        const float TreeHeight = 3f;

        frame.Draw(new Sprite(sprites!)
        {
            Region = new PixelRegion(128, 0, 128, 128),
            Position = placeOnGround + new Vector3(0f, TreeHeight / 2f, 0f),
            Size = new Vector2(TreeHeight),
            Facing = SpriteFacing.Upright,
        });
    }
}
