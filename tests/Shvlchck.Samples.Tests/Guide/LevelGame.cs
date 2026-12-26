using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>A character that walks and jumps through a level, seen from the side.</summary>
internal sealed class LevelGame : Game
{
    /// <summary>The same number as <c>pixelsPerUnit</c> in <c>game.json</c>. A tile is one unit wide.</summary>
    private const int TilePixels = 16;

    // Speeds are in tiles per second. In a real game they belong in a data file.
    private const float WalkSpeed = 6f;
    private const float JumpSpeed = 13f;
    private const float Gravity = 36f;
    private const float FastestFall = 18f;

    private readonly TileMap map;
    private readonly TileBox walker;
    private readonly AnimationSheet animations;
    private readonly AnimationPlayer player;
    private readonly LevelCamera camera;

    private Vector2 previousFeet;
    private float upSpeed;
    private bool facesLeft;

    private SpriteSheet? tiles;
    private AnimationPicture? picture;
    private ScrollingBackground? background;

    public LevelGame(GameStart start)
    {
        int stepsPerSecond = start.Data.ReadGameFile().StepsPerSecond;
        LevelFile level = start.Data.Read("level.json", LevelFile.Format);
        map = TileMap.Load(start.Data, "level.json", level.Map);

        TileMark startMark = map.Marks.First(mark => mark.Name == "start");
        walker = new TileBox(map, width: 0.6f, height: 0.8f, startMark.BottomCenter);
        previousFeet = walker.BottomCenter;

        animations = AnimationSheet.Load(start.Data, "walker.json", "stand", "walk", "jump");
        player = new AnimationPlayer(animations, "stand", stepsPerSecond);

        Camera view = new() { ViewHeight = 11.25f, MinimumViewWidth = 20f };
        camera = new LevelCamera(level.Camera, view, new Vector2(map.Columns, map.Rows), walker.BottomCenter, stepsPerSecond);
    }

    protected override void Load(GameDevices devices)
    {
        tiles = new SpriteSheet(devices.Graphics.CreateTexture(PaintTiles(), TextureFilter.Pixelated), TilePixels);
        picture = new AnimationPicture(animations, devices.Graphics);
        background = new ScrollingBackground([new BackgroundLayer(PaintHills(), Speed: 0.5f)], TilePixels, devices.Graphics);
    }

    protected override void Update(StepTime time, InputState input)
    {
        previousFeet = walker.BottomCenter;
        Walk(input.GetStrength("move-right") - input.GetStrength("move-left"), time.StepSeconds);
        JumpOrFall(input.WasPressed("start"), time.StepSeconds);
        ShowMovement();
        camera.Follow(walker.BottomCenter, input.ScreenSize, walker.IsOnGround);
    }

    private void Walk(float direction, float seconds)
    {
        if (direction != 0f)
        {
            facesLeft = direction < 0f;
        }

        walker.MoveSideways(direction * WalkSpeed * seconds, staysOnGround: walker.IsOnGround);
    }

    private void JumpOrFall(bool wantsToJump, float seconds)
    {
        upSpeed = walker.IsOnGround && wantsToJump ? JumpSpeed : MathF.Max(upSpeed - (Gravity * seconds), -FastestFall);
        bool isFree = upSpeed > 0f ? walker.MoveUp(upSpeed * seconds) : walker.MoveDown(-upSpeed * seconds);

        if (!isFree)
        {
            upSpeed = 0f;
        }
    }

    private void ShowMovement()
    {
        float distance = walker.BottomCenter.X - previousFeet.X;
        string name = !walker.IsOnGround ? "jump" : distance != 0f ? "walk" : "stand";

        if (player.Animation.Name != name)
        {
            player.Play(name);
        }

        player.Step(distance);
    }

    protected override void Draw(Frame frame)
    {
        Camera view = camera.GetCamera(frame.Blend, frame.ScreenSize);
        frame.UseCamera(view);
        frame.Clear(background!.Air);
        background.Draw(frame, view, layer: -1);
        DrawTiles(frame, view);

        Vector2 feet = Vector2.Lerp(previousFeet, walker.BottomCenter, frame.Blend);
        frame.Draw(picture!.CreateSprite(player.GetCellBetweenSteps(frame.Blend), feet, isMirrored: facesLeft));
    }

    private void DrawTiles(Frame frame, Camera view)
    {
        // Only the tiles in view, and one more on each side.
        Vector2 middle = new(view.Target.X, view.Target.Y);
        Vector2 halfView = view.GetViewSize(frame.ScreenSize) / 2f;
        TileRange visible = TileRange.Find(middle - halfView, middle + halfView).Grow(1);

        for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
        {
            for (int row = visible.FirstRow; row <= visible.LastRow; row++)
            {
                TileShape shape = map.GetShape(column, row);

                if (shape != TileShape.Empty)
                {
                    frame.Draw(new Sprite(tiles!)
                    {
                        Region = new PixelRegion((int)shape * TilePixels, 0, TilePixels, TilePixels),
                        Position = new Vector3(column + 0.5f, row + 0.5f, 0f),
                    });
                }
            }
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("x", walker.BottomCenter.X);
        state.Add("y", walker.BottomCenter.Y);
        state.Add("isOnGround", walker.IsOnGround);
        state.Add("animation", player.Animation.Name);
        state.Add("viewX", camera.Center.X);
    }

    /// <summary>Paints one tile for each shape beside each other. A real game loads a picture instead, with <c>Image.Load</c>.</summary>
    private static Image PaintTiles()
    {
        Color grass = new(0.35f, 0.65f, 0.3f);
        Color earth = new(0.45f, 0.32f, 0.22f);
        TileShape[] shapes = Enum.GetValues<TileShape>();
        Image tiles = new(shapes.Length * TilePixels, TilePixels);

        foreach (TileShape shape in shapes)
        {
            for (int fromLeft = 0; fromLeft < TilePixels; fromLeft++)
            {
                int height = (int)MathF.Round(shape.GetGroundHeight((fromLeft + 0.5f) / TilePixels) * TilePixels);
                int lowest = shape == TileShape.Ledge ? height - 4 : 0;

                for (int fromBottom = lowest; fromBottom < height; fromBottom++)
                {
                    Color color = height - fromBottom <= 2 ? grass : earth;
                    tiles.SetPixel(((int)shape * TilePixels) + fromLeft, TilePixels - 1 - fromBottom, color);
                }
            }
        }

        return tiles;
    }

    /// <summary>Paints one hill. Its left and right side are equally high, so there is no seam where the picture repeats.</summary>
    private static Image PaintHills()
    {
        Image hills = new(width: 160, height: 120);

        for (int x = 0; x < hills.Width; x++)
        {
            float height = 80f + (20f * MathF.Cos(x * MathF.Tau / hills.Width));

            for (int y = 0; y < hills.Height; y++)
            {
                bool isHill = hills.Height - y <= height;
                hills.SetPixel(x, y, isHill ? new Color(0.45f, 0.65f, 0.65f) : new Color(0.65f, 0.85f, 0.95f));
            }
        }

        return hills;
    }
}
