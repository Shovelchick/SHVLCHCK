using Shvlchck.Core;

namespace Shvlchck.PixelArt;

/// <summary>What comes after a movement.</summary>
internal sealed record NextMotion
{
    [DataValue("The name of the movement.")]
    public required string Motion { get; init; }

    [DataValue("The picture with which it begins. Pictures count from 0.", Minimum = 0, Maximum = 600)]
    public required int Frame { get; init; }
}

/// <summary>A name for a moment in a movement.</summary>
internal sealed record Moment
{
    [DataValue(
        "The name.",
        Pattern = "^[a-z0-9]+(-[a-z0-9]+)*$",
        PatternMeaning = "lowercase letters, digits and single hyphens, such as foot-down")]
    public required string Name { get; init; }

    [DataValue("The picture. Pictures count from 0.", Minimum = 0, Maximum = 600)]
    public required int Frame { get; init; }
}
