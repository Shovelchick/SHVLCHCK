namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>What covers what. A higher layer is in front.</summary>
internal static class DrawLayer
{
    public const int Ground = 0;

    /// <summary>Everything that stands on the ground. <see cref="DrawOrder{T}"/> decides what is in front of what.</summary>
    public const int Standing = 1;

    /// <summary>The signs above the enemies. No tree may hide a warning.</summary>
    public const int Signs = 2;

    public const int Boxes = 3;
    public const int Shade = 4;
    public const int Panel = 5;
    public const int Text = 6;
}
