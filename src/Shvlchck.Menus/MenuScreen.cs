using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>A setting that a line of a menu shows and changes. The menu does this without any code of the game.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuSetting>))]
public enum MenuSetting
{
    /// <summary>The volume of the music, with a bar.</summary>
    MusicVolume,

    /// <summary>The volume of all other sounds, with a bar.</summary>
    EffectsVolume,

    /// <summary>Whether the game covers the whole screen.</summary>
    FullScreen,
}

/// <summary>A line of a menu, for data files. It has either an action or a setting.</summary>
/// <typeparam name="TAction">An enum of the game with everything that its lines can do, such as Play and Quit.</typeparam>
public sealed record MenuItem<TAction>
    where TAction : struct, Enum
{
    /// <summary>Gets the text.</summary>
    [DataValue("The text.")]
    public required string Text { get; init; }

    /// <summary>Gets what the game does when the line is chosen, or null for a setting.</summary>
    [DataValue("What it does when it is chosen. A line has either this or 'setting'.")]
    public TAction? Action { get; init; }

    /// <summary>Gets the setting that the line shows and changes, or null.</summary>
    [DataValue("The setting that it shows and changes. A line has either this or 'action'.")]
    public MenuSetting? Setting { get; init; }

    /// <summary>Gets a text for the right end of the line, such as a best time, or null. Code usually gives this one.</summary>
    [DataValue("A second text, at the right end of the line. Without it the first one stands in the middle.")]
    public string? Value { get; init; }
}

/// <summary>A screen with a menu, for data files. A game can add values of its own in a record that inherits this one.</summary>
/// <typeparam name="TAction">An enum of the game with everything that its lines can do, such as Play and Quit.</typeparam>
public record MenuScreen<TAction>
    where TAction : struct, Enum
{
    /// <summary>Gets the large text.</summary>
    [DataValue("The large text.")]
    public required string Heading { get; init; }

    /// <summary>Gets where the top of the heading is.</summary>
    [DataValue("Where the top of the heading is.", Minimum = 0, Maximum = 10000)]
    public required float HeadingTop { get; init; }

    /// <summary>Gets the text below the heading, or null.</summary>
    [DataValue("The text below the heading. Without it there is none.")]
    public string? Note { get; init; }

    /// <summary>Gets where the top of the text below the heading is.</summary>
    [DataValue("Where the top of the text below the heading is.", Minimum = 0, Maximum = 10000)]
    public required float NoteTop { get; init; }

    /// <summary>Gets the lines from top to bottom.</summary>
    [DataValue("The lines that can be chosen, from top to bottom.")]
    public required IReadOnlyList<MenuItem<TAction>> Items { get; init; }

    /// <summary>Gets where the top of the first line is.</summary>
    [DataValue("Where the top of the first line is.", Minimum = 0, Maximum = 10000)]
    public required float ItemsTop { get; init; }
}
