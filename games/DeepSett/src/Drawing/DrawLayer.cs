namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>What covers what. A higher layer is in front.</summary>
internal static class DrawLayer
{
    public const int Ground = 0;

    /// <summary>Everything that stands on the ground. <see cref="DrawOrder{T}"/> decides what is in front of what.</summary>
    public const int Standing = 1;

    public const int Boxes = 2;
    public const int Panel = 3;
    public const int Text = 4;
}
