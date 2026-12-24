using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MixedScene;

/// <summary>Shows sprites in front of, behind and passing through a turning cube. The space bar switches the view.</summary>
internal sealed class MixedSceneGame(GameData data, CameraView startingView) : Game
{
    private const float CubeSize = 2.6f;
    private const double SecondsPerTurn = 12;

    private static readonly Color Background = new(0.13f, 0.16f, 0.25f);
    private static readonly Color GhostTint = new(0.75f, 0.90f, 1f, 0.75f);

    // The camera looks down a little and from the left, so that both views show the depth of the scene.
    private readonly Camera camera = new()
    {
        View = startingView,
        ViewHeight = 7.5f,
        Rotation = Quaternion.CreateFromYawPitchRoll(yaw: -0.35f, pitch: -0.30f, roll: 0f),
    };

    private GameWindow? window;
    private SceneSprites? regions;
    private SpriteSheet? sprites;
    private Texture? crate;
    private Mesh? cube;
    private float previousTurn;
    private float currentTurn;

    protected override void Load(GameDevices devices)
    {
        window = devices.Window;
        SceneArt art = data.Read(SceneArt.FileName, SceneArt.Format);
        regions = art.Sprites;
        sprites = new SpriteSheet(CreateTexture(devices.Graphics, art.SpritesPicture), art.SpritePixelsPerUnit);
        crate = CreateTexture(devices.Graphics, art.CratePicture);
        cube = devices.Graphics.CreateMesh(ShadedCube.Create(CubeSize));
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            window?.ShowLicenses();
        }

        if (input.WasPressed("switch-view"))
        {
            camera.View = camera.View == CameraView.Flat ? CameraView.Perspective : CameraView.Flat;
        }

        previousTurn = currentTurn;
        currentTurn += (float)(Math.Tau / (SecondsPerTurn * time.StepsPerSecond));
    }

    protected override void Draw(Frame frame)
    {
        if (regions is null || sprites is null || crate is null || cube is null)
        {
            throw new InvalidOperationException("The engine draws only after loading.");
        }

        frame.Clear(Background);
        frame.UseCamera(camera);
        DrawCube(frame, cube, crate);
        DrawSprites(frame, sprites, regions);
    }

    protected override void ReportState(GameState state)
    {
        state.Add("view", camera.View);
        state.Add("cubeTurn", currentTurn);
    }

    private Texture CreateTexture(GraphicsDevice graphics, string pictureName)
    {
        return graphics.CreateTexture(Image.Load(data, pictureName));
    }

    private void DrawCube(Frame frame, Mesh cube, Texture crate)
    {
        float turn = float.Lerp(previousTurn, currentTurn, frame.Blend);
        frame.Draw(new MeshInstance(cube, crate) { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn) });
    }

    private static void DrawSprites(Frame frame, SpriteSheet sprites, SceneSprites regions)
    {
        // Behind the cube, which hides a part of it.
        frame.Draw(new Sprite(sprites)
        {
            Region = regions.Tree.Pixels,
            Position = new Vector3(-0.9f, 1.3f, -2.5f),
            Size = new Vector2(3f, 3f),
        });

        // Through the middle of the cube, so only its two ends stick out.
        frame.Draw(new Sprite(sprites)
        {
            Region = regions.Arrow.Pixels,
            Position = new Vector3(0f, -0.2f, 0f),
            Rotation = 0.12f,
        });

        // In front of the cube.
        frame.Draw(new Sprite(sprites) { Region = regions.Ball.Pixels, Position = new Vector3(-0.2f, -1f, 2f) });

        // The nearer ghost is drawn first on purpose. The engine still draws it over the farther one.
        Sprite ghost = new(sprites) { Region = regions.Ghost.Pixels, Tint = GhostTint };
        frame.Draw(ghost with { Position = new Vector3(2.5f, -1.5f, 1.8f) });
        frame.Draw(ghost with { Position = new Vector3(3f, -1.1f, 0.6f) });

        // Behind the cube, but on a higher layer, so the cube does not hide it.
        frame.Draw(new Sprite(sprites)
        {
            Region = regions.Star.Pixels,
            Position = new Vector3(2f, 1f, -2.5f),
            Layer = 1,
        });
    }
}
