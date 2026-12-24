using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Drawing;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;
using Shvlchck.MarbleRun.Tests.Courses;

namespace Shvlchck.MarbleRun.Tests.Drawing;

public sealed class CourseMeshTests
{
    private static readonly LookFile Look = new()
    {
        Background = Color.Black,
        LightTiles = new Color(1f, 0f, 0f),
        DarkTiles = new Color(0f, 1f, 0f),
        GroundSides = new Color(0f, 0f, 1f),
        Walls = new Color(1f, 1f, 0f),
        Platforms = new Color(0f, 1f, 1f),
        Bumpers = new Color(1f, 0f, 1f),
        Light = new LightLook { Right = 0f, Up = 1f, Near = 0f, Darkest = 0.5f },
        Marble = new MarbleLook { FirstColor = Color.White, SecondColor = Color.Black, FieldsAround = 6, FieldsDown = 4, Sides = 8 },
        LooseMarbles = new MarbleLook { FirstColor = Color.Black, SecondColor = Color.White, FieldsAround = 2, FieldsDown = 1, Sides = 8 },
    };

    [Fact]
    public void TheMeshHasTheTrianglesOfTheCourse()
    {
        Course course = CourseFiles.Create("0 1", "0 .").WithWall(0, 0, 1, 0).Build();

        MeshData mesh = CourseMesh.Create(course.Faces, Look);

        Assert.Equal(course.Faces.Count * 3, mesh.Indices.Length);

        for (int index = 0; index < course.Faces.Count; index++)
        {
            CourseFace face = course.Faces[index];
            Assert.Equal(
                (face.First, face.Second, face.Third),
                (mesh.Vertices[mesh.Indices[index * 3]].Position,
                    mesh.Vertices[mesh.Indices[(index * 3) + 1]].Position,
                    mesh.Vertices[mesh.Indices[(index * 3) + 2]].Position));
        }
    }

    /// <summary>The light comes from straight above, so level ground is as bright as its color and an upright side is darker.</summary>
    [Fact]
    public void EachPartHasItsColorAndSidesAreDarker()
    {
        Course course = CourseFiles.Create("0 0").WithWall(2, 0, 2, 1).Build();

        MeshData mesh = CourseMesh.Create(course.Faces, Look);

        AssertColor(CoursePart.LightTile, isLevel: true, new Color(1f, 0f, 0f));
        AssertColor(CoursePart.DarkTile, isLevel: true, new Color(0f, 1f, 0f));
        AssertColor(CoursePart.GroundSide, isLevel: false, new Color(0f, 0f, 0.75f));
        AssertColor(CoursePart.Wall, isLevel: true, new Color(1f, 1f, 0f));
        AssertColor(CoursePart.Wall, isLevel: false, new Color(0.75f, 0.75f, 0f));

        void AssertColor(CoursePart part, bool isLevel, Color expected)
        {
            int index = course.Faces.ToList().FindIndex(face => face.Part == part && IsLevel(face) == isLevel);
            Color color = mesh.Vertices[index * 3].Color;
            Assert.Equal(expected.Red, color.Red, 0.001f);
            Assert.Equal(expected.Green, color.Green, 0.001f);
            Assert.Equal(expected.Blue, color.Blue, 0.001f);
        }
    }

    [Fact]
    public void TheMarbleHasFieldsInTwoColors()
    {
        Image pattern = MarblePattern.Create(Look.Marble);

        int field = pattern.Width / 6;
        Assert.Equal(field * 4, pattern.Height);
        Assert.Equal(Color.White, pattern.GetPixel(0, 0));
        Assert.Equal(Color.Black, pattern.GetPixel(field, 0));
        Assert.Equal(Color.Black, pattern.GetPixel(0, field));
        Assert.Equal(Color.White, pattern.GetPixel(field, field));

        // The left and the right edge meet at the back of the marble, where the colors have to alternate too.
        Assert.NotEqual(pattern.GetPixel(0, 0), pattern.GetPixel(pattern.Width - 1, 0));
    }

    private static bool IsLevel(CourseFace face)
    {
        return MathF.Abs(Vector3.Normalize(Vector3.Cross(face.Second - face.First, face.Third - face.First)).Y) > 0.99f;
    }
}
