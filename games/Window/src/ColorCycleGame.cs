using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Window;

/// <summary>Slowly fades the background through a few colors.</summary>
internal sealed class ColorCycleGame : Game
{
    private const double SecondsPerColor = 4;

    private static readonly Color[] Colors =
    [
        new(0.10f, 0.35f, 0.45f),
        new(0.35f, 0.20f, 0.50f),
        new(0.60f, 0.25f, 0.30f),
        new(0.55f, 0.45f, 0.15f),
    ];

    private GameWindow? window;
    private Color previousColor = Colors[0];
    private Color currentColor = Colors[0];

    protected override void Load(GameDevices devices)
    {
        window = devices.Window;
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            window?.ShowLicenses();
        }

        previousColor = currentColor;
        currentColor = GetColorAt(time.TotalSeconds);
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(Color.Blend(previousColor, currentColor, frame.Blend));
    }

    private static Color GetColorAt(double seconds)
    {
        double position = seconds / SecondsPerColor % Colors.Length;
        int index = (int)position;
        Color nextColor = Colors[(index + 1) % Colors.Length];
        return Color.Blend(Colors[index], nextColor, (float)(position - index));
    }
}
