using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>
/// The meshes and pictures of one course: its ground, its pieces and its markers. Make a new one for each attempt at a course,
/// and dispose the old one first.
/// </summary>
internal sealed class CoursePicture : IDisposable
{
    /// <summary>A plate lies this much above the ground, so that the two do not flicker.</summary>
    private const float PlateLift = 0.02f;

    /// <summary>How far a pole stands from the corner of its zone, so that it does not stand inside a wall.</summary>
    private const float PoleInset = 0.3f;

    private readonly List<Mesh> meshes = [];
    private readonly List<Marker> checkpointMarkers = [];
    private readonly List<Marker> finishMarkers = [];
    private readonly List<Vector3> polePlaces = [];
    private readonly Mesh course;
    private readonly Mesh pole;
    private readonly Mesh[] platforms;
    private readonly Mesh[] looseMarbles;
    private readonly Sprite[] scenery;
    private readonly LookFile look;

    /// <param name="graphics">The graphics card.</param>
    /// <param name="attempt">The attempt at the course that is shown.</param>
    /// <param name="look">The colors and sizes.</param>
    /// <param name="sceneryPicture">The picture with all kinds of scenery.</param>
    /// <param name="courseName">The file of the course, for error messages.</param>
    public CoursePicture(GraphicsDevice graphics, CourseAttempt attempt, LookFile look, Texture sceneryPicture, string courseName)
    {
        this.look = look;
        Course shape = attempt.Course;
        scenery = SceneryPictures.Create(shape.Scenery, look.Scenery, sceneryPicture, courseName);
        course = Keep(graphics, CourseMesh.Create([.. shape.Faces, .. shape.Bumpers.SelectMany(bumper => bumper.Faces)], look));
        platforms = [.. shape.Platforms.Select(platform => Keep(graphics, CourseMesh.Create(platform.Faces, look)))];
        looseMarbles =
        [
            .. attempt.Run.LooseMarbles.Select(
                marble => Keep(graphics, MeshData.CreateBall(marble.Radius, look.LooseMarbles.Sides))),
        ];

        FlagLook flags = look.Flags;
        pole = Keep(graphics, MeshData.CreateBox(new Vector3(flags.PoleThickness, flags.PoleHeight, flags.PoleThickness)));

        for (int index = 0; index < shape.Checkpoints.Count; index++)
        {
            AddCheckpoint(graphics, shape.Checkpoints[index], index + 1);
        }

        AddFinish(graphics, shape.Finish);
    }

    /// <summary>Gets whether its meshes are freed.</summary>
    public bool IsDisposed { get; private set; }

    /// <param name="frame">The picture to draw on.</param>
    /// <param name="attempt">The attempt at the course.</param>
    /// <param name="white">A white texture.</param>
    /// <param name="looseMarblePattern">The texture of the marbles that nobody steers.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps, or 1 while everything stands still.</param>
    public void Draw(Frame frame, CourseAttempt attempt, Texture white, Texture looseMarblePattern, float blend)
    {
        frame.Draw(new MeshInstance(course, white));

        for (int index = 0; index < platforms.Length; index++)
        {
            MovingSurface platform = attempt.Run.Platforms[index];
            frame.Draw(new MeshInstance(platforms[index], white)
            {
                Position = Vector3.Lerp(platform.PreviousPosition, platform.Position, blend),
            });
        }

        for (int index = 0; index < looseMarbles.Length; index++)
        {
            DrawBall(frame, attempt.Run.LooseMarbles[index], looseMarbles[index], looseMarblePattern, blend);
        }

        DrawMarkers(frame, attempt, white);

        foreach (Sprite sprite in scenery)
        {
            frame.Draw(sprite);
        }
    }

    public void Dispose()
    {
        IsDisposed = true;

        foreach (Mesh mesh in meshes)
        {
            mesh.Dispose();
        }
    }

    public static void DrawBall(Frame frame, Ball ball, Mesh mesh, Texture pattern, float blend)
    {
        frame.Draw(new MeshInstance(mesh, pattern)
        {
            Position = Vector3.Lerp(ball.PreviousPosition, ball.Position, blend),
            Rotation = Quaternion.Slerp(ball.PreviousRotation, ball.Rotation, blend),
        });
    }

    private void DrawMarkers(Frame frame, CourseAttempt attempt, Texture white)
    {
        foreach (Marker marker in checkpointMarkers)
        {
            Color color = marker.Checkpoint <= attempt.CheckpointsReached ? look.CheckpointReached : look.Checkpoint;
            frame.Draw(new MeshInstance(marker.Mesh, white) { Position = marker.Place, IsLit = marker.IsLit, Tint = color });
        }

        foreach (Marker marker in finishMarkers)
        {
            frame.Draw(new MeshInstance(marker.Mesh, white) { Position = marker.Place, IsLit = marker.IsLit });
        }

        foreach (Vector3 place in polePlaces)
        {
            frame.Draw(new MeshInstance(pole, white) { Position = place, Tint = look.Flags.Pole });
        }
    }

    private void AddCheckpoint(GraphicsDevice graphics, Zone zone, int number)
    {
        Vector3 size = zone.NearRight - zone.FarLeft;
        Mesh plate = Keep(graphics, CreatePlate(size, columns: 1, rows: 1, Color.White, Color.White));
        Mesh cloth = Keep(graphics, CreateCloth(look.Flags.ClothWidth, columns: 1, rows: 1, Color.White, Color.White));
        checkpointMarkers.Add(new Marker(plate, zone.FarLeft + new Vector3(0f, PlateLift, 0f), IsLit: true, number));

        // The cloth has its own color in every light, so that the state of a checkpoint is easy to see.
        Vector3 top = AddPole(zone.FarLeft + new Vector3(PoleInset, 0f, PoleInset));
        checkpointMarkers.Add(new Marker(cloth, top, IsLit: false, number));
    }

    private void AddFinish(GraphicsDevice graphics, Zone zone)
    {
        Vector3 size = zone.NearRight - zone.FarLeft;

        // Fields of half a tile.
        int columns = Math.Max((int)MathF.Round(size.X), 2);
        int rows = Math.Max((int)MathF.Round(size.Z), 2);
        finishMarkers.Add(new Marker(
            Keep(graphics, CreatePlate(size, columns, rows, look.FinishLight, look.FinishDark)),
            zone.FarLeft + new Vector3(0f, PlateLift, 0f),
            IsLit: true));

        Vector3 left = AddPole(zone.FarLeft + new Vector3(PoleInset, 0f, PoleInset));
        Vector3 right = AddPole(zone.FarLeft + new Vector3(size.X - PoleInset, 0f, PoleInset));
        FlagLook flags = look.Flags;
        finishMarkers.Add(new Marker(
            Keep(graphics, CreateCloth(flags.ClothWidth, columns: 3, rows: 2, look.FinishLight, look.FinishDark)),
            left,
            IsLit: false));
        finishMarkers.Add(new Marker(
            Keep(graphics, CreateCloth(-flags.ClothWidth, columns: 3, rows: 2, look.FinishLight, look.FinishDark)),
            right,
            IsLit: false));
    }

    /// <returns>The top of the pole, where its cloth hangs.</returns>
    private Vector3 AddPole(Vector3 onGround)
    {
        polePlaces.Add(onGround + new Vector3(0f, look.Flags.PoleHeight / 2f, 0f));
        return onGround + new Vector3(0f, look.Flags.PoleHeight, 0f);
    }

    private static MeshData CreatePlate(Vector3 size, int columns, int rows, Color first, Color second)
    {
        return MarkerMesh.Create(new Vector3(size.X, 0f, 0f), new Vector3(0f, 0f, size.Z), columns, rows, first, second);
    }

    private MeshData CreateCloth(float width, int columns, int rows, Color first, Color second)
    {
        return MarkerMesh.Create(
            new Vector3(width, 0f, 0f),
            new Vector3(0f, -look.Flags.ClothHeight, 0f),
            columns,
            rows,
            first,
            second,
            bothSides: true);
    }

    private Mesh Keep(GraphicsDevice graphics, MeshData data)
    {
        Mesh mesh = graphics.CreateMesh(data);
        meshes.Add(mesh);
        return mesh;
    }

    /// <summary>A plate or a cloth that marks a checkpoint or the finish.</summary>
    /// <param name="Mesh">Its shape.</param>
    /// <param name="Place">Where it is.</param>
    /// <param name="IsLit">Whether the light changes it.</param>
    /// <param name="Checkpoint">The number of its checkpoint, counted from 1, or 0 for the finish.</param>
    private readonly record struct Marker(Mesh Mesh, Vector3 Place, bool IsLit, int Checkpoint = 0);
}
