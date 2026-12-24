using System.Numerics;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Makes the light from what the look file says.</summary>
internal static class CourseLight
{
    public static Light Create(LightLook look)
    {
        return new Light
        {
            // The file says where the light is, and the engine wants to know where it goes.
            Direction = -new Vector3(look.Right, look.Up, look.Near),
            Color = look.Color,
            Strength = look.Strength,
            AmbientColor = look.AmbientColor,
            AmbientStrength = look.AmbientStrength,
            ShadowDistance = look.ShadowDistance,
        };
    }
}
