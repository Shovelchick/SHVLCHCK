using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Jukebox;

/// <summary>Lets the player choose and press buttons with the mouse, the keyboard or a gamepad.</summary>
/// <param name="source">The buttons. The first one is chosen at the start. A button can change which ones there are.</param>
/// <param name="look">The size of the buttons.</param>
/// <param name="camera">The camera that shows them, to find the one under the mouse.</param>
internal sealed class ButtonPanel(JukeboxButtons source, ButtonLook look, Camera camera)
{
    public IReadOnlyList<JukeboxButton> Buttons => source.Visible;

    /// <summary>The button that the keyboard and the gamepad press.</summary>
    public JukeboxButton Chosen { get; private set; } = source.Visible[0];

    public void Step(InputState input)
    {
        MoveWithKeys(input);
        JukeboxButton? underMouse = FindUnderMouse(input);

        if (input.HasMouseMoved && underMouse is not null)
        {
            Chosen = underMouse;
        }

        if (input.WasPressed("click") && underMouse is not null)
        {
            Chosen = underMouse;
            PressChosen();
        }

        if (input.WasPressed("press-button"))
        {
            PressChosen();
        }
    }

    /// <summary>After the button for the next page, the one in the same place is chosen, so that it can be pressed again.</summary>
    private void PressChosen()
    {
        Chosen.Press();
        Chosen = Buttons.First(button => button.Center == Chosen.Center);
    }

    private void MoveWithKeys(InputState input)
    {
        MoveIfPressed(input, "choose-up", Vector2.UnitY);
        MoveIfPressed(input, "choose-down", -Vector2.UnitY);
        MoveIfPressed(input, "choose-left", -Vector2.UnitX);
        MoveIfPressed(input, "choose-right", Vector2.UnitX);
    }

    private void MoveIfPressed(InputState input, string action, Vector2 direction)
    {
        if (input.WasPressed(action))
        {
            Chosen = FindNext(direction) ?? Chosen;
        }
    }

    /// <summary>Finds the nearest button in a direction, also in another group. There is none at the edge of the panel.</summary>
    private JukeboxButton? FindNext(Vector2 direction)
    {
        return Buttons
            .Where(button => IsInDirection(button.Center - Chosen.Center, direction))
            .MinBy(button => Vector2.DistanceSquared(button.Center, Chosen.Center));
    }

    /// <summary>Says whether a way leads more in the direction than to its sides.</summary>
    private static bool IsInDirection(Vector2 way, Vector2 direction)
    {
        float along = Vector2.Dot(way, direction);
        return along > 0f && (way - (along * direction)).Length() < along;
    }

    private JukeboxButton? FindUnderMouse(InputState input)
    {
        if (input.MousePosition is not Vector2 mouse || camera.ScreenToWorld(mouse, input.ScreenSize) is not Vector3 place)
        {
            return null;
        }

        return Buttons.FirstOrDefault(button =>
            MathF.Abs(place.X - button.Center.X) <= look.Width / 2f && MathF.Abs(place.Y - button.Center.Y) <= look.Height / 2f);
    }
}
