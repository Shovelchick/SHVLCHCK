using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.TileMaps;

/// <summary>What the ground of a tile looks like to something that moves.</summary>
/// <remarks>A slope is named after the way that it goes up. A gentle one is two tiles long, so it has a low and a high half.</remarks>
[JsonConverter(typeof(DataEnumConverter<TileShape>))]
public enum TileShape
{
    /// <summary>Nothing. Everything goes through it.</summary>
    Empty,

    /// <summary>Ground that fills the whole tile.</summary>
    Solid,

    /// <summary>Holds only what comes from above. Everything else goes through it.</summary>
    Ledge,

    /// <summary>From the lower left corner to the upper right one.</summary>
    SteepUpRight,

    /// <summary>From the lower right corner to the upper left one.</summary>
    SteepUpLeft,

    /// <summary>From the lower left corner to the middle of the right side.</summary>
    GentleUpRightLow,

    /// <summary>From the middle of the left side to the upper right corner.</summary>
    GentleUpRightHigh,

    /// <summary>From the lower right corner to the middle of the left side.</summary>
    GentleUpLeftLow,

    /// <summary>From the middle of the right side to the upper left corner.</summary>
    GentleUpLeftHigh,
}
