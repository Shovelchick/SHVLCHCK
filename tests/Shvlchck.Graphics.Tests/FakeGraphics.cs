using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

/// <summary>Makes textures and meshes that exist only as descriptions, for tests that never reach a graphics card.</summary>
internal static unsafe class FakeGraphics
{
    public static Texture CreateTexture(int width = 64, int height = 64, bool isSeeThrough = false)
    {
        return new Texture(null!, null, width, height, TextureFilter.Smooth, isSeeThrough);
    }

    public static SpriteSheet CreateSheet(int width = 64, int height = 64)
    {
        return new SpriteSheet(CreateTexture(width, height), pixelsPerUnit: 32f);
    }

    public static MeshInstance CreateMesh(int layer = 0, float z = 0f, bool isSeeThrough = false)
    {
        return new MeshInstance(new Mesh(null!, null, null, indexCount: 3, isSeeThrough: false), CreateTexture())
        {
            Position = new Vector3(0f, 0f, z),
            Tint = new Color(1f, 1f, 1f, isSeeThrough ? 0.5f : 1f),
            Layer = layer,
        };
    }

    /// <summary>Makes a frame that accepts these textures and meshes.</summary>
    public static Frame CreateFrame()
    {
        Frame frame = new(device: null);
        frame.Begin(blend: 1f, new ScreenSize(1280, 720));
        return frame;
    }
}
