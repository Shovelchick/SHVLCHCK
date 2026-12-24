using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>A rectangle in a menu, where Y points down.</summary>
internal readonly record struct MenuBox(float Left, float Top, float Width, float Height)
{
    public float Right => Left + Width;

    public Vector2 Center => new(Left + (Width / 2f), Top + (Height / 2f));

    public bool Contains(Vector2 place)
    {
        return place.X >= Left && place.X < Right && place.Y >= Top && place.Y < Top + Height;
    }
}

/// <summary>Where the picture that <c>menus.json</c> describes is on a real screen.</summary>
/// <param name="Scale">How many pixels one unit of the menus has.</param>
/// <param name="Origin">The top left corner of the picture, in pixels.</param>
internal readonly record struct MenuFit(float Scale, Vector2 Origin)
{
    public Vector2 ToScreen(Vector2 place)
    {
        return Origin + (place * Scale);
    }

    public Vector2 FromScreen(Vector2 pixel)
    {
        return (pixel - Origin) / Scale;
    }
}

/// <summary>Works out the places in the menus. Drawing and the mouse both use it, so they always agree.</summary>
internal sealed class MenuLayout(MenusFile file)
{
    public float MiddleX => file.DesignWidth / 2f;

    /// <summary>Makes the menus as large as possible, and puts them in the middle of the screen.</summary>
    public MenuFit Fit(ScreenSize screen)
    {
        Vector2 design = new(file.DesignWidth, file.DesignHeight);
        Vector2 pixels = new(screen.Width, screen.Height);
        float scale = MathF.Min(pixels.X / design.X, pixels.Y / design.Y);
        return new MenuFit(scale, (pixels - (design * scale)) / 2f);
    }

    /// <summary>Gives the area of a line that can be chosen.</summary>
    public MenuBox GetRow(MenuScreen screen, int index)
    {
        MenuStyle style = file.Style;
        return new MenuBox(
            MiddleX - (style.RowWidth / 2f), screen.ItemsTop + (index * style.RowHeight), style.RowWidth, style.RowHeight);
    }

    /// <summary>Gives the bar for a volume in a line.</summary>
    public MenuBox GetSlider(MenuBox row)
    {
        SliderStyle slider = file.Style.Slider;
        return new MenuBox(
            row.Right - slider.RightSpace - slider.Width, row.Center.Y - (slider.Height / 2f), slider.Width, slider.Height);
    }

    /// <summary>Finds the line at a place, or null when there is none.</summary>
    public int? FindRow(MenuScreen screen, Vector2 place)
    {
        for (int index = 0; index < screen.Items.Count; index++)
        {
            if (GetRow(screen, index).Contains(place))
            {
                return index;
            }
        }

        return null;
    }
}
