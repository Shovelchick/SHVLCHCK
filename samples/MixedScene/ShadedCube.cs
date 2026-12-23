using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.MixedScene;

/// <summary>Makes a cube whose sides are light and dark, because the engine has no lamps yet.</summary>
internal static class ShadedCube
{
    private const int VerticesPerSide = 4;

    /// <summary>How bright each side is: front, back, right, left, top and bottom.</summary>
    private static readonly float[] SideBrightness = [0.90f, 0.75f, 0.60f, 0.80f, 1f, 0.40f];

    public static MeshData Create(float size)
    {
        MeshData box = MeshData.CreateBox(new Vector3(size));
        MeshVertex[] vertices = box.Vertices.ToArray();

        for (int index = 0; index < vertices.Length; index++)
        {
            float brightness = SideBrightness[index / VerticesPerSide];
            vertices[index] = vertices[index] with { Color = new Color(brightness, brightness, brightness) };
        }

        return new MeshData(vertices, box.Indices);
    }
}
