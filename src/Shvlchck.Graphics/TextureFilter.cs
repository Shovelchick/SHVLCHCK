namespace Shvlchck.Graphics;

/// <summary>How a texture looks when it is drawn larger, smaller or turned.</summary>
public enum TextureFilter
{
    /// <summary>Mixes neighboring pixels, which suits painted and rendered art.</summary>
    Smooth,

    /// <summary>Keeps hard edges between pixels, which suits pixel art.</summary>
    Pixelated,
}
