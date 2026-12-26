using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine.Tests;

/// <summary>Remembers what the engine asks it to do, and draws a red square on a blue background.</summary>
internal sealed class RecordingGame(GameStart? start = null) : Game
{
    private SpriteSheet? square;
    private GameWindow? window;

    /// <summary>What the engine called, in order.</summary>
    public List<string> Calls { get; } = [];

    /// <summary>A random number from each step.</summary>
    public List<int> Rolls { get; } = [];

    /// <summary>The game closes its window in this step.</summary>
    public long? LastStep { get; init; }

    /// <summary>The game throws an error in this step.</summary>
    public long? BrokenStep { get; init; }

    public bool SaysNothing { get; init; }

    /// <summary>How strong the action "jump" was in each step.</summary>
    public List<float> JumpStrengths { get; } = [];

    /// <summary>Whether the window had lost the focus, for each step.</summary>
    public List<bool> FocusLosses { get; } = [];

    /// <summary>The files that were dragged onto the window. The first step is 0.</summary>
    public List<(int Step, DroppedFile File)> DroppedFiles { get; } = [];

    public float DrawnBlend { get; private set; }

    public ScreenSize DrawnSize { get; private set; }

    /// <summary>The size of the picture that the last step was told.</summary>
    public ScreenSize SteppedSize { get; private set; }

    protected internal override void Load(GameDevices devices)
    {
        Calls.Add("load");
        window = devices.Window;
        Image white = new(1, 1);
        white.SetPixel(0, 0, Color.White);
        square = new SpriteSheet(devices.Graphics.CreateTexture(white), pixelsPerUnit: 1f);
    }

    protected internal override void Update(StepTime time, InputState input)
    {
        SteppedSize = input.ScreenSize;
        Calls.Add($"step {time.StepNumber} of {time.StepsPerSecond}");
        DroppedFiles.AddRange(input.DroppedFiles.Select(file => (FocusLosses.Count, file)));
        FocusLosses.Add(input.WasFocusLost);

        // Most tests have no actions, and then asking for one is an error.
        if (input.ActionNames.Contains("jump"))
        {
            JumpStrengths.Add(input.GetStrength("jump"));
        }

        if (start is not null)
        {
            Rolls.Add(start.Random.NextInteger(1, 1_000_000));
        }

        if (time.StepNumber == BrokenStep)
        {
            throw new InvalidOperationException("The game is broken.");
        }

        if (time.StepNumber == LastStep)
        {
            window!.Close();
        }
    }

    protected internal override void ReportState(GameState state)
    {
        if (!SaysNothing)
        {
            state.Add("jumps", JumpStrengths.Count(strength => strength > 0f));
            state.Add("lastRoll", Rolls.LastOrDefault());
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
