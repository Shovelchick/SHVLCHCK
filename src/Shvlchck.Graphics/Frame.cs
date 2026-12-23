using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>One picture that a game draws. The engine shows it when the game's draw method returns.</summary>
/// <remarks>The engine reuses this object, so do not keep it after the draw method returns.</remarks>
public sealed class Frame
{
    internal Frame()
    {
    }

    /// <summary>Gets how far this picture is between the last two simulation steps, from 0 to 1.</summary>
    /// <remarks>
    /// Draw a moving thing at <c>previous + ((current - previous) * Blend)</c>, where the two values are from before and
    /// after the last step. Movement then looks smooth on every display.
    /// </remarks>
    public float Blend { get; private set; }

    /// <summary>The color behind everything else.</summary>
    internal Color BackgroundColor { get; private set; }

    /// <summary>Fills the whole picture with one color. A frame that is never cleared is black.</summary>
    /// <param name="color">The color to fill the picture with.</param>
    public void Clear(Color color)
    {
        BackgroundColor = color;
    }

    /// <summary>Makes the frame ready for a new picture.</summary>
    internal void Begin(float blend)
    {
        Blend = blend;
        BackgroundColor = Color.Black;
    }
}
