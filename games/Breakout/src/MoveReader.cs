using Shvlchck.Core;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout;

/// <summary>Finds out how the player moves the paddle.</summary>
/// <param name="camera">The camera that shows the field, so that the paddle goes to the place under the mouse.</param>
internal sealed class MoveReader(Camera camera)
{
    public PlayerMove Read(InputState input)
    {
        return new PlayerMove(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            FindMouseTarget(input),
            input.WasPressed("launch"));
    }

    private float? FindMouseTarget(InputState input)
    {
        return input is { HasMouseMoved: true, MousePosition: { } pointer }
            ? camera.ScreenToWorld(pointer, input.ScreenSize)?.X
            : null;
    }
}
