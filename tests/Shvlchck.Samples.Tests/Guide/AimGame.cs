using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Shows which place in the world is under the mouse.</summary>
internal sealed class AimGame(GameStart start) : Game
{
    private readonly Camera camera = new()
    {
        Target = new Vector3(100f, 50f, 0f),
        ViewHeight = 20f,
        MinimumViewWidth = 30f,
    };

    private Font? font;
    private Vector2 aim;

    protected override void Load(GameDevices devices)
    {
        font = Font.Load(start.Data, "fonts/plain.json", devices.Graphics);
    }

    protected override void Update(StepTime time, InputState input)
    {
        if (input.MousePosition is Vector2 mouse && camera.ScreenToWorld(mouse, input.ScreenSize) is Vector3 place)
        {
            aim = new Vector2(place.X, place.Y);
        }
    }

    protected override void Draw(Frame frame)
    {
        frame.UseCamera(camera);

        // In the world: units, Y points up, and the camera moves it.
        frame.Draw(new Text(font!, "Here")
        {
            LineHeight = 1f,
            Position = new Vector3(aim, 0f),
            Alignment = TextAlignment.Center,
        });

        // On the screen: pixels from the top left, Y points down, and no camera moves it.
        float lineHeight = frame.ScreenSize.Height * 0.06f;
        frame.DrawOnScreen(new Text(font!, $"X {aim.X:0.0}, Y {aim.Y:0.0}")
        {
            LineHeight = lineHeight,
            Position = new Vector3(lineHeight, lineHeight, 0f),
        });
    }

    protected override void ReportState(GameState state)
    {
        state.Add("aim", aim);
    }
}
