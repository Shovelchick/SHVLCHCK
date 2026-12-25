using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>A map in a data file. Use it as the type of a property, and read it with <see cref="TileMapReader"/>.</summary>
internal sealed record TileMapEntry
{
    [DataValue(
        "What each character of the drawing in 'rows' is. A name here is one character that a US keyboard has, but not a space, a "
            + "double quote or a backslash.")]
    public required IReadOnlyDictionary<string, TileEntry> Legend { get; init; }

    [DataValue(
        "The map as a drawing made of text, with one text for each row of tiles, from the top to the bottom. Each character is a "
            + "tile that 'legend' explains. All rows need the same number of characters.")]
    public required IReadOnlyList<string> Rows { get; init; }
}

/// <summary>What a character in the drawing of a map means.</summary>
internal sealed record TileEntry
{
    [DataValue(
        "The ground of the tile. A ledge holds only what comes from above. A slope is named after the way that it goes up. A steep "
            + "one is one tile long. A gentle one is two tiles long, so its low half and its high half stand side by side.")]
    public required TileShape Shape { get; init; }

    [DataValue(
        "A name for what is at the tile. The game decides which names it knows and what they mean. Leave it out for a tile that is "
            + "only ground or empty.",
        Pattern = "^[a-z0-9]+(-[a-z0-9]+)*$",
        PatternMeaning = "lowercase letters, digits and single hyphens, such as start")]
    public string? Mark { get; init; }
}
