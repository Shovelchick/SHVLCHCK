using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>Where the picture that a <see cref="MenuStyle"/> describes is on a real screen.</summary>
/// <param name="Scale">How many pixels one unit of the menus has.</param>
/// <param name="Origin">The top left corner of the picture, in pixels.</param>
internal readonly record struct MenuFit(float Scale, Vector2 Origin)
{
    /// <summary>Makes the menus as large as possible, and puts them in the middle of the screen.</summary>
    public static MenuFit Create(MenuStyle style, ScreenSize screen)
    {
        Vector2 design = new(style.DesignWidth, style.DesignHeight);
        Vector2 pixels = new(screen.Width, screen.Height);
        float scale = MathF.Min(pixels.X / design.X, pixels.Y / design.Y);
        return new MenuFit(scale, (pixels - (design * scale)) / 2f);
    }

    public Vector2 ToScreen(Vector2 place)
    {
        return Origin + (place * Scale);
    }

    public Vector2 FromScreen(Vector2 pixel)
    {
        return (pixel - Origin) / Scale;
    }
}
