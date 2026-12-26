using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>The size and color of a text, for data files.</summary>
public sealed record TextStyle
{
    /// <summary>Gets the distance from one line to the next.</summary>
    [DataValue("The distance from one line to the next. The letters are a bit smaller.", Minimum = 0.1, Maximum = 1000)]
    public required float LineHeight { get; init; }

    /// <summary>Gets the color.</summary>
    [DataValue("The color.")]
    public required Color Color { get; init; }
}

/// <summary>How the bar that shows a volume looks, for data files. It is a part of a <see cref="MenuStyle"/>.</summary>
public sealed record SliderStyle
{
    /// <summary>Gets the width at full volume.</summary>
    [DataValue("The width at full volume.", Minimum = 1, Maximum = 10000)]
    public required float Width { get; init; }

    /// <summary>Gets the height.</summary>
    [DataValue("The height.", Minimum = 1, Maximum = 1000)]
    public required float Height { get; init; }

    /// <summary>Gets the space between the bar and the right end of the line.</summary>
    [DataValue("The space between the bar and the right end of the line, where the number is.", Minimum = 0, Maximum = 10000)]
    public required float RightSpace { get; init; }

    /// <summary>Gets the color of the part that is still free.</summary>
    [DataValue("The color of the part that is still free.")]
    public required Color EmptyColor { get; init; }

    /// <summary>Gets the color of the part that shows the volume.</summary>
    [DataValue("The color of the part that shows the volume.")]
    public required Color FullColor { get; init; }
}

/// <summary>The font, sizes and colors that all menus of a game share. Use it as the type of a property in a data file.</summary>
/// <remarks>
/// All places and sizes are for a picture of <see cref="DesignWidth"/> by <see cref="DesignHeight"/>. It is made as large as the
/// screen allows, and stands in its middle.
/// </remarks>
public sealed record MenuStyle
{
    /// <summary>Gets the name of the font's JSON file.</summary>
    [DataValue("The font of the menus.", FileExtension = ".json")]
    public required string Font { get; init; }

    /// <summary>Gets the width of the picture that all places and sizes are for.</summary>
    [DataValue(
        "The width of the picture that all places and sizes in the menus are for. On other screens the menus grow or shrink.",
        Minimum = 100,
        Maximum = 10000)]
    public required float DesignWidth { get; init; }

    /// <summary>Gets the height of that picture.</summary>
    [DataValue("The height of that picture. Places are counted from its top.", Minimum = 100, Maximum = 10000)]
    public required float DesignHeight { get; init; }

    /// <summary>Gets what covers the game behind a menu.</summary>
    [DataValue("What covers the game behind a menu.")]
    public required Color Shade { get; init; }

    /// <summary>Gets the look of a heading.</summary>
    [DataValue("The heading of a menu.")]
    public required TextStyle Heading { get; init; }

    /// <summary>Gets the look of the text below a heading.</summary>
    [DataValue("The text below a heading.")]
    public required TextStyle Note { get; init; }

    /// <summary>Gets the look of the lines that can be chosen.</summary>
    [DataValue("The lines that can be chosen.")]
    public required TextStyle Item { get; init; }

    /// <summary>Gets the color of the text of the selected line.</summary>
    [DataValue("The color of the text of the selected line.")]
    public required Color SelectedColor { get; init; }

    /// <summary>Gets the color behind the selected line.</summary>
    [DataValue("The color behind the selected line.")]
    public required Color SelectedRowColor { get; init; }

    /// <summary>Gets the width of a line.</summary>
    [DataValue("The width of a line. The mouse can click anywhere in it.", Minimum = 10, Maximum = 10000)]
    public required float RowWidth { get; init; }

    /// <summary>Gets the height of a line.</summary>
    [DataValue("The height of a line.", Minimum = 1, Maximum = 1000)]
    public required float RowHeight { get; init; }

    /// <summary>Gets the space between the ends of a line and its texts, when it has a text at both ends.</summary>
    [DataValue("The space between the ends of a line and its texts, when it shows a setting or a value.", Minimum = 0, Maximum = 1000)]
    public required float RowMargin { get; init; }

    /// <summary>Gets the look of the bar that shows a volume.</summary>
    [DataValue("The bar that shows a volume. The mouse can drag it.")]
    public required SliderStyle Slider { get; init; }

    /// <summary>Gets how much a key changes a volume.</summary>
    [DataValue("How much a key changes a volume, which goes from 0 to 100.", Minimum = 1, Maximum = 100)]
    public required int VolumeStep { get; init; }

    /// <summary>Gets the text for a setting that is on.</summary>
    [DataValue("The text for a setting that is on.")]
    public required string On { get; init; }

    /// <summary>Gets the text for a setting that is off.</summary>
    [DataValue("The text for a setting that is off.")]
    public required string Off { get; init; }
}
