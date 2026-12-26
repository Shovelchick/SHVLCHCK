using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>Hair that hangs from the head. It is always a little late, because each joint follows the one before it.</summary>
internal sealed class SwingingHair
{
    /// <summary>Several small moves for each picture, because stiff hair would tremble with large ones.</summary>
    private const int MovesPerPicture = 6;

    private readonly HairPart part;
    private readonly Vector3 tie;
    private readonly Vector3 direction;
    private readonly Vector3[] joints;
    private readonly Vector3[] velocities;

    public SwingingHair(HairPart part, Skeleton skeleton)
    {
        this.part = part;
        tie = new Vector3(part.Tie[0], part.Tie[1], part.Tie[2]);
        direction = Vector3.Normalize(new Vector3(part.Direction[0], part.Direction[1], part.Direction[2]));
        joints = new Vector3[part.Thickness.Count];
        velocities = new Vector3[part.Thickness.Count];

        for (int index = 0; index < joints.Length; index++)
        {
            joints[index] = skeleton.Head.GetPlace(tie + (direction * part.JointDistance * index));
        }
    }

    public IReadOnlyList<Vector3> Joints => joints;

    /// <summary>Moves on by one picture.</summary>
    /// <param name="skeleton">Where the head is now.</param>
    /// <param name="air">How fast the air moves past the person, in pixels per second.</param>
    /// <param name="seconds">How long the picture is shown.</param>
    public void Move(Skeleton skeleton, Vector3 air, float seconds)
    {
        Vector3 oldTie = joints[0];
        Vector3 newTie = skeleton.Head.GetPlace(tie);

        for (int move = 1; move <= MovesPerPicture; move++)
        {
            joints[0] = Vector3.Lerp(oldTie, newTie, (float)move / MovesPerPicture);
            MoveJoints(skeleton, air, seconds / MovesPerPicture);
        }
    }

    private void MoveJoints(Skeleton skeleton, Vector3 air, float seconds)
    {
        Vector3 wantedDirection = skeleton.Head.GetWay(direction);

        for (int index = 1; index < joints.Length; index++)
        {
            Vector3 before = joints[index - 1];
            Vector3 wantedPlace = before + (wantedDirection * part.JointDistance);
            Vector3 push = ((wantedPlace - joints[index]) * part.Stiffness)
                - (Vector3.UnitY * part.Gravity)
                + ((air - velocities[index]) * part.AirDrag);

            Vector3 place = joints[index] + ((velocities[index] + (push * seconds)) * seconds);
            place = KeepBehindBack(place, skeleton.Chest);
            place = before + (LetFall(LimitBend(place - before, wantedDirection)) * part.JointDistance);
            velocities[index] = (place - joints[index]) / seconds;
            joints[index] = place;
            wantedDirection = (place - before) / part.JointDistance;
        }
    }

    private Vector3 KeepBehindBack(Vector3 place, Axes chest)
    {
        Vector3 fromChest = chest.Find(place);
        return fromChest.Y < 0f && fromChest.X > -part.BehindBack ? chest.GetPlace(fromChest with { X = -part.BehindBack }) : place;
    }

    /// <summary>Turns a direction down when it does not point down enough.</summary>
    private Vector3 LetFall(Vector3 current)
    {
        float highest = -Angle.Sin(part.LeastFall);
        Vector3 level = current with { Y = 0f };

        return current.Y <= highest || level.Length() < 0.001f
            ? current
            : (Vector3.Normalize(level) * Angle.Cos(part.LeastFall)) + (Vector3.UnitY * highest);
    }

    /// <summary>Turns a direction back when it is too far from the wanted one, so that the hair does not go through the head.</summary>
    private Vector3 LimitBend(Vector3 way, Vector3 wantedDirection)
    {
        Vector3 current = way.Length() > 0.001f ? Vector3.Normalize(way) : wantedDirection;
        float turn = MathF.Acos(Math.Clamp(Vector3.Dot(current, wantedDirection), -1f, 1f));
        float most = float.DegreesToRadians(part.MostBend);

        if (turn <= most)
        {
            return current;
        }

        Vector3 aside = current - (wantedDirection * Vector3.Dot(current, wantedDirection));
        Vector3 asideDirection = aside.Length() > 0.001f ? Vector3.Normalize(aside) : Vector3.UnitY;
        return (wantedDirection * MathF.Cos(most)) + (asideDirection * MathF.Sin(most));
    }
}
