using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Makes the flat shapes that mark checkpoints and the finish: plates on the ground and the cloth of flags.</summary>
internal static class MarkerMesh
{
    /// <summary>Makes a rectangle of fields in two colors, like a chessboard. With one field, it has the first color.</summary>
    /// <param name="across">The way from the far left corner to the far right one, or from the top left to the top right.</param>
    /// <param name="down">The way from the far left corner to the near left one, or from the top left to the bottom left.</param>
    /// <param name="columns">How many fields there are from left to right.</param>
    /// <param name="rows">How many there are from top to bottom.</param>
    /// <param name="first">The color of the top left field.</param>
    /// <param name="second">The other color.</param>
    /// <param name="bothSides">Whether it can also be seen from behind, as cloth is.</param>
    public static MeshData Create(
        Vector3 across, Vector3 down, int columns, int rows, Color first, Color second, bool bothSides = false)
    {
        List<MeshVertex> vertices = [];
        List<int> indices = [];

        for (int column = 0; column < columns; column++)
        {
            for (int row = 0; row < rows; row++)
            {
                Vector3 topLeft = (across * column / columns) + (down * row / rows);
                Vector3 width = across / columns;
                Vector3 height = down / rows;
                Color color = (column + row) % 2 == 0 ? first : second;
                Vector3[] corners = [topLeft + height, topLeft + height + width, topLeft + width, topLeft];

                AddQuad(vertices, indices, corners, color);

                if (bothSides)
                {
                    AddQuad(vertices, indices, [corners[1], corners[0], corners[3], corners[2]], color);
                }
            }
        }

        return new MeshData([.. vertices], [.. indices]);
    }

    /// <summary>Adds two triangles. Seen from the front, the corners run counterclockwise.</summary>
    private static void AddQuad(List<MeshVertex> vertices, List<int> indices, Vector3[] corners, Color color)
    {
        int first = vertices.Count;
        vertices.AddRange(corners.Select(corner => new MeshVertex(corner, Vector2.Zero, color)));
        indices.AddRange([first, first + 1, first + 2, first, first + 2, first + 3]);
    }
}
