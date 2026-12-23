using Shvlchck.Core;
using Shvlchck.Games.Breakout.Drawing;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Games.Breakout;

/// <summary>Finds out how the player moves the paddle.</summary>
internal sealed class MoveReader(Field playingField)
{
    private readonly FieldCamera mouseCamera = new(playingField);

    public PlayerMove Read(InputState input)
    {
        return new PlayerMove(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            FindMouseTarget(input),
            input.WasPressed("launch"));
    }

    private float? FindMouseTarget(InputState input)
    {
        return input is { HasPointerMoved: true, PointerPosition: { } pointer }
            ? mouseCamera.Fit(input.ScreenSize).ScreenToWorld(pointer, input.ScreenSize)?.X
            : null;
    }
}
