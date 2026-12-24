using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>Which way a <see cref="Sprite"/> in the world faces. On the screen it makes no difference.</summary>
/// <remarks>Data files write it as "front", "camera" or "upright".</remarks>
[JsonConverter(typeof(DataEnumConverter<SpriteFacing>))]
public enum SpriteFacing
{
    /// <summary>Always the positive Z direction, wherever the camera is. This is right for a flat game.</summary>
    Front = 0,

    /// <summary>The camera, so that the whole picture is always visible. This is right for sparks, smoke and labels.</summary>
    Camera = 1,

    /// <summary>
    /// The camera, but standing upright: the sprite turns only around the vertical axis. This is right for trees and people on
    /// the ground. It throws a shadow. From straight above only its edge is there to see.
    /// </summary>
    Upright = 2,
}
