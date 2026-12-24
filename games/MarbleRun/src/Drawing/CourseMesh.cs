using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Makes the picture of a course or of one of its pieces: its triangles in plain colors, darker where they face away from the light.</summary>
internal static class CourseMesh
{
    public static MeshData Create(IReadOnlyList<CourseFace> faces, LookFile look)
    {
        MeshVertex[] vertices = new MeshVertex[faces.Count * 3];
        int[] indices = [.. Enumerable.Range(0, vertices.Length)];

        for (int index = 0; index < faces.Count; index++)
        {
            CourseFace face = faces[index];
            Color color = Shade(GetColor(face.Part, look), face, look.Light);
            vertices[index * 3] = new MeshVertex(face.First, Vector2.Zero, color);
            vertices[(index * 3) + 1] = new MeshVertex(face.Second, Vector2.Zero, color);
            vertices[(index * 3) + 2] = new MeshVertex(face.Third, Vector2.Zero, color);
        }

        return new MeshData(vertices, indices);
    }

    private static Color GetColor(CoursePart part, LookFile look)
    {
        return part switch
        {
            CoursePart.LightTile => look.LightTiles,
            CoursePart.DarkTile => look.DarkTiles,
            CoursePart.Wall => look.Walls,
            CoursePart.Platform => look.Platforms,
            CoursePart.Bumper => look.Bumpers,
            _ => look.GroundSides,
        };
    }

    private static Color Shade(Color color, CourseFace face, LightLook light)
    {
        Vector3 normal = Vector3.Normalize(Vector3.Cross(face.Second - face.First, face.Third - face.First));
        Vector3 toLight = Vector3.Normalize(new Vector3(light.Right, light.Up, light.Near));

        // 0 for a side that faces away from the light, and 1 for one that faces it.
        float facing = Math.Clamp((Vector3.Dot(normal, toLight) + 1f) / 2f, 0f, 1f);
        return Color.Blend(Color.Black, color, float.Lerp(light.Darkest, 1f, facing));
    }
}
