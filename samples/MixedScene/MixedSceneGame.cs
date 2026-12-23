using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.MixedScene;

/// <summary>Shows sprites in front of, behind and passing through a turning cube. The space bar switches the view.</summary>
internal sealed class MixedSceneGame(CameraView startingView) : Game
{
    private const float PixelsPerUnit = 64f;
    private const float CubeSize = 2.6f;
    private const double SecondsPerTurn = 12;

    private static readonly Color Background = new(0.13f, 0.16f, 0.25f);
    private static readonly Color GhostTint = new(0.75f, 0.90f, 1f, 0.75f);

    private static readonly PixelRegion Ball = new(X: 0, Y: 0, Width: 128, Height: 128);
    private static readonly PixelRegion Tree = new(X: 128, Y: 0, Width: 128, Height: 128);
    private static readonly PixelRegion Ghost = new(X: 256, Y: 0, Width: 128, Height: 128);
    private static readonly PixelRegion Star = new(X: 384, Y: 0, Width: 128, Height: 128);
    private static readonly PixelRegion Arrow = new(X: 0, Y: 128, Width: 384, Height: 64);

    // The camera looks down a little and from the left, so that both views show the depth of the scene.
    private readonly Camera camera = new()
    {
        View = startingView,
        ViewHeight = 7.5f,
        Rotation = Quaternion.CreateFromYawPitchRoll(yaw: -0.35f, pitch: -0.30f, roll: 0f),
    };

    private SpriteSheet? sprites;
    private Texture? crate;
    private Mesh? cube;
    private float previousTurn;
    private float currentTurn;

    public static GameSettings Settings { get; } =
        new() { Title = "SHVLCHCK MixedScene sample - press Space to switch the view" };

    public CameraView View => camera.View;

    public void SwitchView()
    {
        camera.View = View == CameraView.Flat ? CameraView.Perspective : CameraView.Flat;
    }

    protected override void Load(GraphicsDevice graphics)
    {
        sprites = new SpriteSheet(graphics.CreateTexture(EmbeddedArt.Read("Sprites.png")), PixelsPerUnit);
        crate = graphics.CreateTexture(EmbeddedArt.Read("Crate.png"));
        cube = graphics.CreateMesh(ShadedCube.Create(CubeSize));
    }

    protected override void KeyPressed(Key key)
    {
        if (key == Key.Space)
        {
            SwitchView();
        }
    }

    protected override void Update(StepTime time)
    {
        previousTurn = currentTurn;
        currentTurn += (float)(Math.Tau / (SecondsPerTurn * time.StepsPerSecond));
    }

    protected override void Draw(Frame frame)
    {
        if (sprites is null || crate is null || cube is null)
        {
            throw new InvalidOperationException("The engine draws only after loading.");
        }

        frame.Clear(Background);
        frame.UseCamera(camera);
        DrawCube(frame, cube, crate);
        DrawSprites(frame, sprites);
    }

    private void DrawCube(Frame frame, Mesh cube, Texture crate)
    {
        float turn = float.Lerp(previousTurn, currentTurn, frame.Blend);
        frame.Draw(new MeshInstance(cube, crate) { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn) });
    }

    private static void DrawSprites(Frame frame, SpriteSheet sprites)
    {
        // Behind the cube, which hides a part of it.
        frame.Draw(new Sprite(sprites)
        {
            Region = Tree,
            Position = new Vector3(-0.9f, 1.3f, -2.5f),
            Size = new Vector2(3f, 3f),
        });

        // Through the middle of the cube, so only its two ends stick out.
        frame.Draw(new Sprite(sprites) { Region = Arrow, Position = new Vector3(0f, -0.2f, 0f), Rotation = 0.12f });

        // In front of the cube.
        frame.Draw(new Sprite(sprites) { Region = Ball, Position = new Vector3(-0.2f, -1f, 2f) });

        // The nearer ghost is drawn first on purpose. The engine still draws it over the farther one.
        frame.Draw(new Sprite(sprites) { Region = Ghost, Position = new Vector3(2.5f, -1.5f, 1.8f), Tint = GhostTint });
        frame.Draw(new Sprite(sprites) { Region = Ghost, Position = new Vector3(3f, -1.1f, 0.6f), Tint = GhostTint });

        // Behind the cube, but on a higher layer, so the cube does not hide it.
        frame.Draw(new Sprite(sprites)
        {
            Region = Star,
            Position = new Vector3(2f, 1f, -2.5f),
            Layer = 1,
        });
    }
}
