namespace Shvlchck.Graphics.Rendering;

/// <summary>The place of one item in the drawing order. A smaller key is drawn earlier.</summary>
/// <param name="Key">
/// The order. From the highest bits down: the layer, then solid before see-through, then the farthest first.
/// </param>
/// <param name="ItemIndex">The item's place in the draw list.</param>
internal readonly record struct SortEntry(ulong Key, int ItemIndex)
{
    private const int LayerShift = 32;
    private const ulong SeeThroughBit = 1UL << 31;
    private const uint SignBit = 1U << 31;
    private const uint DistanceMask = SignBit - 1;

    /// <summary>Solid things of a layer come first, in any order, because the depth buffer sorts them out.</summary>
    public static ulong CreateSolidKey(int layer)
    {
        return GetLayerBits(layer);
    }

    /// <summary>See-through things come after the solid ones of their layer, from back to front.</summary>
    public static ulong CreateSeeThroughKey(int layer, float distance)
    {
        uint farthestFirst = DistanceMask - (GetOrderedBits(distance) >> 1);
        return GetLayerBits(layer) | SeeThroughBit | farthestFirst;
    }

    private static ulong GetLayerBits(int layer)
    {
        // Flipping the sign puts the negative layers below the positive ones.
        return (ulong)((uint)layer ^ SignBit) << LayerShift;
    }

    /// <summary>Turns a number into bits that have the same order as the numbers, also for negative numbers.</summary>
    private static uint GetOrderedBits(float value)
    {
        uint bits = BitConverter.SingleToUInt32Bits(value);
        return value < 0f ? ~bits : bits | SignBit;
    }
}
