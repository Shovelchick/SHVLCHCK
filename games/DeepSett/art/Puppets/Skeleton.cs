using System.Numerics;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>Where a leg is.</summary>
/// <param name="Hip">Where it begins.</param>
/// <param name="Knee">The knee.</param>
/// <param name="Ankle">The ankle.</param>
/// <param name="Front">The way to the front of the leg.</param>
/// <param name="Boot">The boot. Its place is the ball of the foot.</param>
/// <param name="BootTip">The front of the boot, which bends at the same place.</param>
internal readonly record struct LegJoints(Vector3 Hip, Vector3 Knee, Vector3 Ankle, Vector3 Front, Axes Boot, Axes BootTip);

/// <summary>Where an arm is.</summary>
/// <param name="Shoulder">Where it begins.</param>
/// <param name="Elbow">The elbow.</param>
/// <param name="Hand">The hand.</param>
/// <param name="Front">The way to the front of the arm.</param>
internal readonly record struct ArmJoints(Vector3 Shoulder, Vector3 Elbow, Vector3 Hand, Vector3 Front);

/// <summary>The places of all joints in one picture.</summary>
internal sealed record Skeleton
{
    /// <summary>Up to this height, a foot moves over the picture exactly as far as the ground does.</summary>
    private const float FootHeight = 6f;

    /// <summary>Gets the axes of the hips, whose place is the middle between them.</summary>
    public required Axes Hips { get; init; }

    public required Vector3 Waist { get; init; }

    /// <summary>Gets the axes of the shoulders, whose place is the lower end of the neck.</summary>
    public required Axes Chest { get; init; }

    /// <summary>Gets the axes of the head, whose place is where it sits on the neck.</summary>
    public required Axes Head { get; init; }

    public required LegJoints RightLeg { get; init; }

    public required LegJoints LeftLeg { get; init; }

    public required ArmJoints RightArm { get; init; }

    public required ArmJoints LeftArm { get; init; }

    /// <summary>Gets the axes of the shovel. The place is the end of the grip, and forward is the way to the blade.</summary>
    public required Axes Shovel { get; init; }

    /// <summary>Gets how upright she is, from 1 when she stands to 0 when she is upside down.</summary>
    public required float Upright { get; init; }

    /// <summary>
    /// Gives the same joints as they are in the picture. X is to the right there, Y up, and Z toward the viewer.
    /// </summary>
    /// <param name="view">To which side she looks.</param>
    /// <param name="slant">How much of what is farther away shows higher up.</param>
    public Skeleton SeeFrom(View view, float slant)
    {
        Axes picture = GetAxes(view);

        // The ground is drawn as if seen from straight above, but a person like that would be only a head and shoulders. So she is seen
        // at a slant, and her legs are stretched toward the ground until a foot moves over the picture just as far as the ground does.
        float groundStretch = float.Lerp(1f, 1f / slant, Upright);
        float hipHeight = MathF.Max(Hips.Place.Y, FootHeight + 1f);

        return new Skeleton
        {
            Hips = Hips.MoveInto(picture),
            Waist = picture.GetPlace(Waist),
            Chest = Chest.MoveInto(picture),
            Head = Head.MoveInto(picture),
            RightLeg = SeeLeg(RightLeg),
            LeftLeg = SeeLeg(LeftLeg),
            RightArm = SeeArm(RightArm),
            LeftArm = SeeArm(LeftArm),
            Shovel = Shovel.MoveInto(picture),
            Upright = Upright,
        };

        LegJoints SeeLeg(LegJoints leg)
        {
            Axes boot = leg.Boot.MoveInto(picture);
            Vector3 stretch = Stretch(boot.Place) - boot.Place;
            return new LegJoints(
                picture.GetPlace(leg.Hip),
                Stretch(picture.GetPlace(leg.Knee)),
                picture.GetPlace(leg.Ankle) + stretch,
                picture.GetWay(leg.Front),
                boot with { Place = boot.Place + stretch },
                leg.BootTip.MoveInto(picture) with { Place = boot.Place + stretch });
        }

        ArmJoints SeeArm(ArmJoints arm)
        {
            return new ArmJoints(
                picture.GetPlace(arm.Shoulder), picture.GetPlace(arm.Elbow), picture.GetPlace(arm.Hand), picture.GetWay(arm.Front));
        }

        Vector3 Stretch(Vector3 place)
        {
            float shareOfLeg = Math.Clamp((place.Y - FootHeight) / (hipHeight - FootHeight), 0f, 1f);
            return place with { Z = place.Z * float.Lerp(groundStretch, 1f, shareOfLeg) };
        }
    }

    /// <summary>Gives the axes of a person who looks to a side of the picture.</summary>
    public static Axes GetAxes(View view)
    {
        (float sin, float cos) = (Angle.Sin(view.Degrees), Angle.Cos(view.Degrees));
        return new Axes(Vector3.Zero, new Vector3(sin, 0f, cos), Vector3.UnitY, new Vector3(-cos, 0f, sin));
    }
}
