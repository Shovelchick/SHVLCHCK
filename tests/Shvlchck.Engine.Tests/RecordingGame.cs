using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine.Tests;

/// <summary>Remembers what the engine asks it to do, and draws a red square on a blue background.</summary>
internal sealed class RecordingGame : Game
{
    private SpriteSheet? square;

    /// <summary>What the engine called, in order.</summary>
    public List<string> Calls { get; } = [];

    /// <summary>How strong the action "jump" was in each step.</summary>
    public List<float> JumpStrengths { get; } = [];

    public float DrawnBlend { get; private set; }

    public ScreenSize DrawnSize { get; private set; }

    protected internal override void Load(GameDevices devices)
    {
        Calls.Add("load");
        Image white = new(1, 1);
        white.SetPixel(0, 0, Color.White);
        square = new SpriteSheet(devices.Graphics.CreateTexture(white), pixelsPerUnit: 1f);
    }

    protected internal override void Update(StepTime time, InputState input)
    {
        Calls.Add($"step {time.StepNumber} of {time.StepsPerSecond}");

        // Most tests have no actions, and then asking for one is an error.
        if (input.ActionNames.Contains("jump"))
        {
            JumpStrengths.Add(input.GetStrength("jump"));
        }
    }

    protected internal override void Draw(Frame frame)
    {
        Calls.Add("draw");
        DrawnBlend = frame.Blend;
        DrawnSize = frame.ScreenSize;
        frame.Clear(new Color(0f, 0f, 1f));
        frame.Draw(new Sprite(square!) { Size = new Vector2(5f, 5f), Tint = new Color(1f, 0f, 0f) });
    }
}
