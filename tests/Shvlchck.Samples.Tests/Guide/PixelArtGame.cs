using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Walks along an endless wall of pixel art. Its <c>game.json</c> turns pixel art on.</summary>
internal sealed class PixelArtGame(GameStart start) : Game
{
    /// <summary>The same number as <c>pixelsPerUnit</c> in <c>game.json</c>. A tile is one unit wide.</summary>
    private const int TilePixels = 16;

    private const float WalkSpeed = 5f;

    // 20 by 11.25 tiles of 16 pixels are 320 by 180 pixels of the art.
    private readonly Camera camera = new() { ViewHeight = 11.25f, MinimumViewWidth = 20f };

    private Font? font;
    private SpriteSheet? tiles;
    private float previousX;
    private float x;

    protected override void Load(GameDevices devices)
    {
        font = Font.Load(start.Data, "fonts/plain.json", devices.Graphics);
        tiles = new SpriteSheet(devices.Graphics.CreateTexture(PaintTile(), TextureFilter.Pixelated), TilePixels);
    }

    protected override void Update(StepTime time, InputState input)
    {
        previousX = x;
        x += (input.GetStrength("move-right") - input.GetStrength("move-left")) * WalkSpeed * time.StepSeconds;
    }

    protected override void Draw(Frame frame)
    {
        camera.Target = new Vector3(float.Lerp(previousX, x, frame.Blend), 0f, 0f);
        frame.UseCamera(camera);
        frame.Clear(new Color(0.2f, 0.25f, 0.35f));

        // Only the tiles in view, and one more on each side.
        float halfWidth = (camera.GetViewSize(frame.ScreenSize).X / 2f) + 1f;
        int first = (int)MathF.Floor(camera.Target.X - halfWidth);
        int last = (int)MathF.Ceiling(camera.Target.X + halfWidth);

        for (int column = first; column <= last; column++)
        {
            for (int row = -4; row < 0; row++)
            {
                frame.Draw(new Sprite(tiles!) { Position = new Vector3(column + 0.5f, row + 0.5f, 0f) });
            }
        }

        // Texts on the screen are not pixel art. They stay sharp in every window.
        float lineHeight = frame.ScreenSize.Height * 0.06f;
        frame.DrawOnScreen(new Text(font!, $"X {x:0.0}")
        {
            LineHeight = lineHeight,
            Position = new Vector3(lineHeight, lineHeight, 0f),
        });
    }

    /// <summary>A real game loads a picture instead, with <c>Image.Load</c>.</summary>
    private static Image PaintTile()
    {
        Image tile = new(TilePixels, TilePixels);

        for (int fromTop = 0; fromTop < TilePixels; fromTop++)
        {
            for (int fromLeft = 0; fromLeft < TilePixels; fromLeft++)
            {
                bool isJoint = fromTop % 8 == 0 || fromLeft == (fromTop < 8 ? 0 : 8);
                float brightness = isJoint ? 0.35f : 0.6f + (0.05f * ((fromLeft + fromTop) % 2));
                tile.SetPixel(fromLeft, fromTop, new Color(brightness, brightness * 0.6f, brightness * 0.4f));
            }
        }

        return tile;
    }
}
