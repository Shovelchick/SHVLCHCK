using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>A square that starts at a random place and moves with the player.</summary>
internal sealed class SquareGame(GameStart start) : Game
{
    private const float UnitsPerSecond = 6f;

    private SpriteSheet? white;
    private float x = start.Random.NextFloat(-5f, 5f);
    private float previousX;

    // Once, before the first step. Textures, fonts and sounds are made here.
    protected override void Load(GameDevices devices)
    {
        Image pixel = new(1, 1);
        pixel.SetPixel(0, 0, Color.White);
        white = new SpriteSheet(devices.Graphics.CreateTexture(pixel), pixelsPerUnit: 1f);
    }

    // Always the same number of times per second. Everything that changes the game belongs here.
    protected override void Update(StepTime time, InputState input)
    {
        previousX = x;
        x += (input.GetStrength("move-right") - input.GetStrength("move-left")) * UnitsPerSecond * time.StepSeconds;
    }

    // Once for each picture, which can be more or less often than Update. It must not change the game.
    protected override void Draw(Frame frame)
    {
        frame.Clear(new Color(0.1f, 0.1f, 0.2f));
        frame.Draw(new Sprite(white!) { Position = new Vector3(float.Lerp(previousX, x, frame.Blend), 0f, 0f) });
    }

    // For the run command and for tests.
    protected override void ReportState(GameState state)
    {
        state.Add("x", x);
    }
}
