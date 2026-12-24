using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Makes the picture of a course or of one of its pieces: its triangles in plain colors.</summary>
/// <remarks>Every triangle has its own vertices, so the light shows a sharp edge between two sides.</remarks>
internal static class CourseMesh
{
    public static MeshData Create(IReadOnlyList<CourseFace> faces, LookFile look)
    {
        MeshVertex[] vertices = new MeshVertex[faces.Count * 3];
        int[] indices = [.. Enumerable.Range(0, vertices.Length)];

        for (int index = 0; index < faces.Count; index++)
        {
            CourseFace face = faces[index];
            Color color = GetColor(face.Part, look);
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
            CoursePart.Pit => look.Pit,
            _ => look.GroundSides,
        };
    }
}
