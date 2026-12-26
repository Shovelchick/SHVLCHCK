using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Menus;

/// <summary>Draws menus on top of everything else. What is drawn later covers what was drawn before.</summary>
public sealed class MenuPainter
{
    private readonly MenuStyle style;
    private readonly Font font;
    private readonly SpriteSheet white;

    /// <summary>Prepares for drawing. Call this while the game loads.</summary>
    /// <param name="style">The sizes and colors.</param>
    /// <param name="font">The font, which <see cref="Font.Load"/> reads with the name in <see cref="MenuStyle.Font"/>.</param>
    /// <param name="graphics">The graphics card.</param>
    public MenuPainter(MenuStyle style, Font font, GraphicsDevice graphics)
    {
        ArgumentNullException.ThrowIfNull(style);
        ArgumentNullException.ThrowIfNull(font);
        ArgumentNullException.ThrowIfNull(graphics);
        this.style = style;
        this.font = font;

        Image pixel = new(1, 1);
        pixel.SetPixel(0, 0, Color.White);
        white = new SpriteSheet(graphics.CreateTexture(pixel), pixelsPerUnit: 1f);
    }

    /// <summary>Covers the game with the shade, and draws a menu on it.</summary>
    /// <typeparam name="TAction">The game's enum with everything that a line can do.</typeparam>
    /// <param name="frame">The picture to draw on.</param>
    /// <param name="menu">The menu.</param>
    /// <param name="note">
    /// The text below the heading, when the game puts something into it, such as a score. Without it, the one of the screen.
    /// </param>
    public void Draw<TAction>(Frame frame, Menu<TAction> menu, string? note = null)
        where TAction : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(menu);
        MenuScreen<TAction> screen = menu.Screen;
        Vector2 wholeScreen = new(frame.ScreenSize.Width, frame.ScreenSize.Height);
        DrawPixels(frame, wholeScreen / 2f, wholeScreen, style.Shade);
        Write(frame, screen.Heading, style.Heading, style.DesignWidth / 2f, screen.HeadingTop);

        if ((note ?? screen.Note) is string shownNote)
        {
            Write(frame, shownNote, style.Note, style.DesignWidth / 2f, screen.NoteTop);
        }

        for (int index = 0; index < screen.Items.Count; index++)
        {
            DrawItem(frame, menu, index);
        }
    }

    /// <summary>Tells the player that something could not be read or saved. Draws nothing when all is well.</summary>
    /// <param name="frame">The picture to draw on.</param>
    /// <param name="problem">What went wrong, from <see cref="SafePlayerFiles.Problem"/>.</param>
    /// <param name="texts">What to say, and where.</param>
    public void DrawProblem(Frame frame, PlayerFileProblem problem, PlayerFileTexts texts)
    {
        ArgumentNullException.ThrowIfNull(texts);

        if (problem != PlayerFileProblem.None)
        {
            string text = problem == PlayerFileProblem.Unreadable ? texts.Unreadable : texts.NotSaved;
            Write(frame, text, texts.Style, style.DesignWidth / 2f, texts.Top);
        }
    }

    /// <summary>Writes a text of your own on a menu, such as a list of high scores.</summary>
    /// <param name="frame">The picture to draw on.</param>
    /// <param name="content">The text.</param>
    /// <param name="textStyle">Its size and color.</param>
    /// <param name="x">Where it is from the left, in the unit of <see cref="MenuStyle.DesignWidth"/>.</param>
    /// <param name="top">Where its top is, in the same unit.</param>
    /// <param name="alignment">Whether <paramref name="x"/> is its middle, its left end or its right end.</param>
    public void Write(
        Frame frame, string content, TextStyle textStyle, float x, float top, TextAlignment alignment = TextAlignment.Center)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(textStyle);
        MenuFit fit = MenuFit.Create(style, frame.ScreenSize);

        frame.DrawOnScreen(new Text(font, content)
        {
            Position = new Vector3(fit.ToScreen(new Vector2(x, top)), 0f),
            LineHeight = textStyle.LineHeight * fit.Scale,
            Color = textStyle.Color,
            Alignment = alignment,
        });
    }

    private void DrawItem<TAction>(Frame frame, Menu<TAction> menu, int index)
        where TAction : struct, Enum
    {
        MenuItem<TAction> item = menu.Screen.Items[index];
        MenuBox row = menu.GetRow(index);
        bool isSelected = index == menu.SelectedIndex;
        TextStyle textStyle = isSelected ? style.Item with { Color = style.SelectedColor } : style.Item;

        if (isSelected)
        {
            DrawBox(frame, row, style.SelectedRowColor);
        }

        float top = row.Center.Y - (style.Item.LineHeight / 2f);

        if (GetValue(item, menu.Settings?.Current) is not string value)
        {
            Write(frame, item.Text, textStyle, row.Center.X, top);
            return;
        }

        Write(frame, item.Text, textStyle, row.Left + style.RowMargin, top, TextAlignment.Left);
        Write(frame, value, textStyle, row.Right - style.RowMargin, top, TextAlignment.Right);

        if (menu.Settings is SettingsKeeper settings && Menu<TAction>.IsVolume(item.Setting))
        {
            DrawSlider(frame, menu.GetSlider(index), GetVolume(item.Setting, settings.Current) / 100f);
        }
    }

    /// <summary>Gives the text at the right end of a line, or null when the line has only one text.</summary>
    private string? GetValue<TAction>(MenuItem<TAction> item, PlayerSettings? settings)
        where TAction : struct, Enum
    {
        if (settings is null || item.Setting is null)
        {
            return item.Value;
        }

        return item.Setting == MenuSetting.FullScreen
            ? settings.IsFullScreen ? style.On : style.Off
            : GetVolume(item.Setting, settings).ToString();
    }

    private static int GetVolume(MenuSetting? setting, PlayerSettings settings)
    {
        return setting == MenuSetting.MusicVolume ? settings.MusicVolume : settings.EffectsVolume;
    }

    private void DrawSlider(Frame frame, MenuBox slider, float fullPart)
    {
        DrawBox(frame, slider, style.Slider.EmptyColor);
        DrawBox(frame, slider with { Width = slider.Width * fullPart }, style.Slider.FullColor);
    }

    private void DrawBox(Frame frame, MenuBox box, Color color)
    {
        MenuFit fit = MenuFit.Create(style, frame.ScreenSize);
        DrawPixels(frame, fit.ToScreen(box.Center), new Vector2(box.Width, box.Height) * fit.Scale, color);
    }

    private void DrawPixels(Frame frame, Vector2 center, Vector2 size, Color color)
    {
        frame.DrawOnScreen(new Sprite(white)
        {
            Position = new Vector3(center, 0f),
            Size = size,
            Tint = color,
        });
    }
}
