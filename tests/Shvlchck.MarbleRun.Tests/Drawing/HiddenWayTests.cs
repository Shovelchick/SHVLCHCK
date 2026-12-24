using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Cameras;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.MarbleRun.Tests.Drawing;

/// <summary>Looks at each course of the real game through its camera, to find scenery that hides the way.</summary>
public sealed class HiddenWayTests
{
    private const float TileSize = 2f;

    /// <summary>How far from the marble the player still has to see the way, in units. It is about half of the picture.</summary>
    private const float SeenDistance = 7f;

    [Theory]
    [InlineData("courses/first-roll.json")]
    [InlineData("courses/moving-ground.json")]
    [InlineData("courses/the-edge.json")]
    public void NoSceneryHidesTheMarbleOrTheWay(string courseName)
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        FollowCameraSettings camera = data.Read(CameraFile.FileName, CameraFile.Format);
        Assert.Equal(0f, camera.DegreesAround);
        SceneryLook look = data.Read(LookFile.FileName, LookFile.Format).Scenery;
        Course course = Course.Load(data, courseName);
        Vector3[] way = FindWay(data.Read(courseName, CourseFile.Format), course.Scenery);
        float lowestPlace = way.Min(place => place.Y);

        // From above, something that ends below the way can never cover it.
        Scenery[] tallScenery = [.. course.Scenery.Where(entry => GetTop(entry, look) > lowestPlace)];
        Assert.NotEmpty(way);

        foreach (Vector3 marble in way)
        {
            Vector3 eye = GetEye(camera, marble);

            foreach (Vector3 seen in way.Where(place => Vector3.Distance(place, marble) <= SeenDistance))
            {
                Scenery? hiding = Array.Find(tallScenery, entry => Covers(entry, look, eye, seen));
                Assert.True(
                    hiding is null, $"{hiding?.Kind} at {hiding?.Place} hides {seen} while the marble is at {marble}. Move it or remove it.");
            }
        }
    }

    [Fact]
    public void ATreeInFrontOfTheWayIsFound()
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        SceneryLook look = data.Read(LookFile.FileName, LookFile.Format).Scenery;
        FollowCameraSettings camera = data.Read(CameraFile.FileName, CameraFile.Format);
        Vector3 marble = new(5f, 0.5f, 5f);

        Assert.True(Covers(new Scenery("tree", new Vector3(5f, 0f, 6f)), look, GetEye(camera, marble), marble));
        Assert.False(Covers(new Scenery("tree", new Vector3(5f, 0f, 3f)), look, GetEye(camera, marble), marble));
        Assert.False(Covers(new Scenery("tree", new Vector3(9f, 0f, 6f)), look, GetEye(camera, marble), marble));
    }

    /// <summary>
    /// The middle of every tile that the marble can roll on, at the height of its center. Small islands with scenery are no part
    /// of the way.
    /// </summary>
    private static Vector3[] FindWay(CourseFile file, IReadOnlyList<Scenery> scenery)
    {
        string[][] rows = [.. file.Ground.Select(row => row.Split(' ', StringSplitOptions.RemoveEmptyEntries))];
        string pit = $"{file.PitHeight}";
        HashSet<(int Column, int Row)> way = [];
        Queue<(int Column, int Row)> next = [];
        IEnumerable<GridPlace> places = [file.Start, file.Finish.On, .. (file.Checkpoints ?? []).Select(checkpoint => checkpoint.On)];

        foreach (GridPlace place in places)
        {
            next.Enqueue((place.Column, place.Row));
        }

        // Everything that is joined to the start, a checkpoint or the finish belongs to the way.
        while (next.TryDequeue(out (int Column, int Row) tile))
        {
            bool isGround = tile.Row >= 0 && tile.Row < rows.Length && tile.Column >= 0 && tile.Column < rows[tile.Row].Length
                && rows[tile.Row][tile.Column] != pit;

            if (isGround && way.Add(tile))
            {
                next.Enqueue((tile.Column - 1, tile.Row));
                next.Enqueue((tile.Column + 1, tile.Row));
                next.Enqueue((tile.Column, tile.Row - 1));
                next.Enqueue((tile.Column, tile.Row + 1));
            }
        }

        Assert.All(scenery, entry => Assert.DoesNotContain(
            ((int)(entry.Place.X / TileSize), (int)(entry.Place.Z / TileSize)), way));

        // A ramp such as 0>2 begins with its lower height for the flat side, which is close enough here.
        return
        [
            .. way.Select(tile => new Vector3(
                (tile.Column + 0.5f) * TileSize,
                (ReadHeight(rows[tile.Row][tile.Column]) * file.HeightStep) + 0.5f,
                (tile.Row + 0.5f) * TileSize)),
        ];
    }

    private static float ReadHeight(string tile)
    {
        return tile.Split('<', '>', '^', 'v').Average(height => float.Parse(height, System.Globalization.CultureInfo.InvariantCulture));
    }

    private static Vector3 GetEye(FollowCameraSettings camera, Vector3 marble)
    {
        (float sine, float cosine) = MathF.SinCos(float.DegreesToRadians(camera.DegreesDown));
        return marble + (new Vector3(0f, sine, cosine) * camera.Distance);
    }

    private static float GetTop(Scenery entry, SceneryLook look)
    {
        SceneryKind kind = look.Kinds[entry.Kind];
        return entry.Place.Y + kind.Above + kind.Height;
    }

    /// <summary>Scenery stands upright and faces the near end, like the camera, so it covers a rectangle at one Z.</summary>
    private static bool Covers(Scenery entry, SceneryLook look, Vector3 eye, Vector3 seen)
    {
        if (entry.Place.Z <= seen.Z || entry.Place.Z >= eye.Z)
        {
            return false;
        }

        SceneryKind kind = look.Kinds[entry.Kind];
        float width = kind.Height * kind.Part.Width / kind.Part.Height;
        Vector3 crossing = Vector3.Lerp(seen, eye, (entry.Place.Z - seen.Z) / (eye.Z - seen.Z));
        return MathF.Abs(crossing.X - entry.Place.X) <= width / 2f
            && crossing.Y >= entry.Place.Y + kind.Above
            && crossing.Y <= GetTop(entry, look);
    }
}
