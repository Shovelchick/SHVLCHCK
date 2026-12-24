using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>What a triangle of a course belongs to.</summary>
internal enum CoursePart
{
    LightTile,
    DarkTile,
    GroundSide,
    Wall,
    Platform,
    Bumper,
    Pit,
}

/// <summary>A triangle of a course. Seen from its front, the corners run counterclockwise.</summary>
internal readonly record struct CourseFace(Vector3 First, Vector3 Second, Vector3 Third, CoursePart Part);
