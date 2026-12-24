using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>Makes simple surfaces for tests.</summary>
internal static class Ground
{
    /// <summary>A surface on which nothing is lost: it neither brakes nor bounces.</summary>
    public static SurfaceMaterial Frictionless { get; } = CreateMaterial(friction: 0f);

    public static SurfaceMaterial CreateMaterial(float friction = 1f, float rollingResistance = 0f, float bounciness = 0f)
    {
        return new SurfaceMaterial { Friction = friction, RollingResistance = rollingResistance, Bounciness = bounciness };
    }

    /// <summary>A flat square around the middle, made of tiles with two triangles each.</summary>
    public static Surface CreateFlat(float halfSize, int tilesPerSide, SurfaceMaterial material)
    {
        return CreateGrid(CreateLines(-halfSize, halfSize, tilesPerSide), CreateLines(-halfSize, halfSize, tilesPerSide), (_, _) => 0f, material);
    }

    /// <summary>A ground whose height changes only along X, made of tiles between the points of the outline.</summary>
    /// <param name="outline">The places along X with their heights, from left to right.</param>
    /// <param name="halfWidth">How far the ground goes in both directions along Z.</param>
    /// <param name="tilesAcross">How many tiles there are along Z.</param>
    /// <param name="material">What it is made of.</param>
    public static Surface CreateFromOutline(Vector2[] outline, float halfWidth, int tilesAcross, SurfaceMaterial material)
    {
        float[] lines = CreateLines(-halfWidth, halfWidth, tilesAcross);
        return CreateGrid([.. outline.Select(point => point.X)], lines, (column, _) => outline[column].Y, material);
    }

    /// <summary>The same points with others between them, on straight lines, so that a ball crosses many more seams.</summary>
    public static Vector2[] Divide(Vector2[] outline, int piecesPerPart)
    {
        List<Vector2> points = [outline[0]];

        for (int part = 1; part < outline.Length; part++)
        {
            for (int piece = 1; piece < piecesPerPart; piece++)
            {
                points.Add(outline[part - 1] + ((outline[part] - outline[part - 1]) * piece / piecesPerPart));
            }

            points.Add(outline[part]);
        }

        return [.. points];
    }

    /// <summary>Tiles between the lines. Neighbors have their diagonals in different directions, so a ball crosses all kinds of seams.</summary>
    public static Surface CreateGrid(float[] linesX, float[] linesZ, Func<int, int, float> getHeight, SurfaceMaterial material)
    {
        SurfaceBuilder builder = new();
        AddGrid(builder, linesX, linesZ, getHeight, material);
        return builder.Build();
    }

    public static void AddGrid(
        SurfaceBuilder builder, float[] linesX, float[] linesZ, Func<int, int, float> getHeight, SurfaceMaterial material)
    {
        for (int column = 0; column < linesX.Length - 1; column++)
        {
            for (int row = 0; row < linesZ.Length - 1; row++)
            {
                Vector3 farLeft = GetCorner(column, row);
                Vector3 farRight = GetCorner(column + 1, row);
                Vector3 nearLeft = GetCorner(column, row + 1);
                Vector3 nearRight = GetCorner(column + 1, row + 1);

                if ((column + row) % 2 == 0)
                {
                    builder.AddTriangle(nearLeft, nearRight, farRight, material);
                    builder.AddTriangle(nearLeft, farRight, farLeft, material);
                }
                else
                {
                    builder.AddTriangle(nearLeft, nearRight, farLeft, material);
                    builder.AddTriangle(nearRight, farRight, farLeft, material);
                }
            }
        }

        Vector3 GetCorner(int column, int row)
        {
            return new Vector3(linesX[column], getHeight(column, row), linesZ[row]);
        }
    }

    /// <summary>A box that is closed on all sides. Each side is divided into tiles.</summary>
    public static Surface CreateBox(Vector3 size, int tilesPerSide, SurfaceMaterial material)
    {
        SurfaceBuilder builder = new();
        AddBox(builder, Vector3.Zero, size, tilesPerSide, material);
        return builder.Build();
    }

    public static void AddBox(SurfaceBuilder builder, Vector3 center, Vector3 size, int tilesPerSide, SurfaceMaterial material)
    {
        (Vector3 Outward, Vector3 Right)[] sides =
        [
            (Vector3.UnitZ, Vector3.UnitX), (-Vector3.UnitZ, -Vector3.UnitX), (Vector3.UnitX, -Vector3.UnitZ),
            (-Vector3.UnitX, Vector3.UnitZ), (Vector3.UnitY, Vector3.UnitX), (-Vector3.UnitY, Vector3.UnitX),
        ];

        foreach ((Vector3 outward, Vector3 right) in sides)
        {
            Vector3 up = Vector3.Cross(outward, right);

            for (int column = 0; column < tilesPerSide; column++)
            {
                for (int row = 0; row < tilesPerSide; row++)
                {
                    Vector3 lowerLeft = GetCorner(column, row);
                    Vector3 upperRight = GetCorner(column + 1, row + 1);
                    builder.AddTriangle(lowerLeft, GetCorner(column + 1, row), upperRight, material);
                    builder.AddTriangle(lowerLeft, upperRight, GetCorner(column, row + 1), material);
                }
            }

            Vector3 GetCorner(int column, int row)
            {
                Vector3 corner = outward + (right * GetShare(column)) + (up * GetShare(row));
                return center + (corner * size / 2f);
            }
        }

        float GetShare(int line)
        {
            return ((float)line / tilesPerSide * 2f) - 1f;
        }
    }

    public static float[] CreateLines(float first, float last, int parts)
    {
        return [.. Enumerable.Range(0, parts + 1).Select(line => first + ((last - first) * line / parts))];
    }
}
