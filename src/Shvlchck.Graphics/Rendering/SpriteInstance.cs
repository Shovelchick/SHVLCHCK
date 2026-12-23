using System.Numerics;
using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>One sprite in the form that Sprite.vert.hlsl reads. The fields are in the same order there.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SpriteInstance
{
    public Vector3 Center;

    /// <summary>In radians, counterclockwise.</summary>
    public float Rotation;

    /// <summary>In world units. A negative width or height mirrors the picture.</summary>
    public Vector2 Size;

    /// <summary>The left, top, right and bottom of the region, where the whole texture is from 0 to 1.</summary>
    public Vector4 TextureArea;

    public PackedColor Tint;

    /// <summary>Checks a sprite and works out the values that it leaves open.</summary>
    public static SpriteInstance Create(in Sprite sprite)
    {
        if (sprite.Sheet is null)
        {
            throw new ArgumentException("The sprite has no sheet. Create it with new Sprite(sheet).", nameof(sprite));
        }

        Texture texture = sprite.Sheet.Texture;
        PixelRegion region = sprite.Region ?? new PixelRegion(0, 0, texture.Width, texture.Height);
        CheckRegion(region, texture);

        Vector2 size = sprite.Size ?? new Vector2(region.Width, region.Height) / sprite.Sheet.PixelsPerUnit;
        NumberCheck.ThrowIfNotFinite(sprite.Position, nameof(sprite.Position));
        NumberCheck.ThrowIfNotFinite(size, nameof(sprite.Size));
        NumberCheck.ThrowIfNotFinite(sprite.Rotation, nameof(sprite.Rotation));

        return new SpriteInstance
        {
            Center = sprite.Position,
            Rotation = sprite.Rotation,
            Size = size,
            TextureArea = new Vector4(
                (float)region.X / texture.Width,
                (float)region.Y / texture.Height,
                (float)(region.X + region.Width) / texture.Width,
                (float)(region.Y + region.Height) / texture.Height),
            Tint = PackedColor.From(sprite.Tint),
        };
    }

    private static void CheckRegion(in PixelRegion region, Texture texture)
    {
        if (!region.IsInside(texture.Width, texture.Height))
        {
            throw new ArgumentException(
                $"The region starts at ({region.X}, {region.Y}) and is {region.Width} by {region.Height} pixels, which is "
                    + $"not a part of the {texture.Width} by {texture.Height} texture.",
                nameof(region));
        }
    }
}
