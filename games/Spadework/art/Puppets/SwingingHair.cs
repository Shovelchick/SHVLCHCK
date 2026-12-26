using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>Hair that hangs from the head. It is always a little late, because each joint follows the one before it.</summary>
internal sealed class SwingingHair
{
    /// <summary>Several small moves for each picture, because stiff hair would tremble with large ones.</summary>
    private const int MovesPerPicture = 6;

    private readonly HairPart part;
    private readonly Vector2[] joints;
    private readonly Vector2[] velocities;

    public SwingingHair(HairPart part, Skeleton skeleton)
    {
        this.part = part;
        joints = new Vector2[part.Thickness.Count];
        velocities = new Vector2[part.Thickness.Count];

        for (int index = 0; index < joints.Length; index++)
        {
            joints[index] = FindTie(skeleton) + (FindWantedDirection(skeleton) * part.JointDistance * index);
        }
    }

    public IReadOnlyList<Vector2> Joints => joints;

    /// <summary>Moves on by one picture.</summary>
    /// <param name="skeleton">Where the head is now.</param>
    /// <param name="air">How fast the air moves past the person, in pixels per second.</param>
    /// <param name="seconds">How long the picture is shown.</param>
    public void Move(Skeleton skeleton, Vector2 air, float seconds)
    {
        Vector2 oldTie = joints[0];
        Vector2 newTie = FindTie(skeleton);

        for (int move = 1; move <= MovesPerPicture; move++)
        {
            joints[0] = Vector2.Lerp(oldTie, newTie, (float)move / MovesPerPicture);
            MoveJoints(FindWantedDirection(skeleton), air, seconds / MovesPerPicture);
        }
    }

    /// <summary>Turns left and right around, for a picture that is mirrored from now on.</summary>
    public void Mirror()
    {
        for (int index = 0; index < joints.Length; index++)
        {
            joints[index].X = -joints[index].X;
            velocities[index].X = -velocities[index].X;
        }
    }

    private void MoveJoints(Vector2 wantedDirection, Vector2 air, float seconds)
    {
        for (int index = 1; index < joints.Length; index++)
        {
            Vector2 before = joints[index - 1];
            Vector2 wantedPlace = before + (wantedDirection * part.JointDistance);
            Vector2 push = ((wantedPlace - joints[index]) * part.Stiffness)
                - (Vector2.UnitY * part.Gravity)
                + ((air - velocities[index]) * part.AirDrag);

            Vector2 place = joints[index] + ((velocities[index] + (push * seconds)) * seconds);
            place = before + (LimitBend(place - before, wantedDirection) * part.JointDistance);
            velocities[index] = (place - joints[index]) / seconds;
            joints[index] = place;
            wantedDirection = (place - before) / part.JointDistance;
        }
    }

    /// <summary>Turns a direction back when it is too far from the wanted one, so that the hair does not go through the head.</summary>
    private Vector2 LimitBend(Vector2 direction, Vector2 wantedDirection)
    {
        float turn = MathF.Atan2(
            (wantedDirection.X * direction.Y) - (wantedDirection.Y * direction.X),
            Vector2.Dot(wantedDirection, direction));
        float most = part.MostBend * MathF.PI / 180f;
        return Vector2.Transform(Vector2.Normalize(wantedDirection), Matrix3x2.CreateRotation(Math.Clamp(turn, -most, most)));
    }

    private Vector2 FindTie(Skeleton skeleton)
    {
        Vector2 tie = new(part.X * Skeleton.Cos(skeleton.HeadTurn), part.Y);
        return skeleton.Head + Skeleton.Rotate(tie, skeleton.HeadTilt);
    }

    private Vector2 FindWantedDirection(Skeleton skeleton)
    {
        Vector2 direction = Skeleton.GetDirection(part.Direction);
        direction.X *= Skeleton.Cos(skeleton.HeadTurn);
        return Skeleton.Rotate(direction, skeleton.HeadTilt);
    }
}
