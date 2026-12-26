using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;

namespace Shvlchck.Games.DeepSett.Art.Drawing;

/// <summary>Draws the curved streak that a fast blade leaves behind, so that a very short swing can be seen at all.</summary>
internal static class StreakPainter
{
    /// <summary>Between two pictures, the streak follows the blade in this many steps, so that it is round.</summary>
    private const int StepsPerPicture = 6;

    /// <returns>The streak, or null when the blade is slow.</returns>
    public static SeenPart? Draw(StreakPart streak, IReadOnlyList<Axes> shovels, PixelGrid grid, SolidPainter painter)
    {
        SeenPart part = new(grid) { HasLine = false };
        bool hasStreak = false;

        for (int index = 0; index + 1 < shovels.Count; index++)
        {
            (Axes from, Axes to) = (shovels[index], shovels[index + 1]);

            if (Vector3.Distance(GetTip(from), GetTip(to)) < streak.LeastSpeed)
            {
                continue;
            }

            hasStreak = true;

            for (int step = 0; step < StepsPerPicture; step++)
            {
                // The older the streak is, the narrower it gets, until only the way of the tip is left.
                float start = (float)step / StepsPerPicture;
                float end = (step + 1f) / StepsPerPicture;
                float startAge = GetAge(index + start, shovels.Count);
                float endAge = GetAge(index + end, shovels.Count);
                AddPiece(part, Turn(from, to, start), Turn(from, to, end), startAge, endAge);
            }
        }

        return hasStreak ? part : null;

        Vector3 GetTip(Axes shovel)
        {
            return shovel.GetPlace(new Vector3(streak.Along[1], 0f, 0f));
        }

        void AddPiece(SeenPart target, Axes start, Axes end, float startAge, float endAge)
        {
            Vector3[] corners = [GetTip(start), GetTip(end), GetInner(end, endAge), GetInner(start, startAge)];
            Vector2[] seen = [.. corners.Select(painter.Project)];
            float nearness = corners.Average(corner => corner.Z);
            Ink ink = new(streak.Material, endAge < 0.45f ? Tone.Light : Tone.Middle);
            PartPicture piece = new(grid);
            piece.Fill(seen, 0f, place => Plate.IsInside(seen, place) ? ink : null);

            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    if (piece[x, y] is Ink found)
                    {
                        target.Add(x, y, found, nearness);
                    }
                }
            }
        }

        Vector3 GetInner(Axes shovel, float age)
        {
            return shovel.GetPlace(new Vector3(float.Lerp(streak.Along[0], streak.Along[1], age), 0f, 0f));
        }
    }

    /// <summary>Says how old a place in the streak is, from 0 for the blade to 1 for the end.</summary>
    private static float GetAge(float index, int count)
    {
        return 1f - (index / (count - 1f));
    }

    private static Axes Turn(Axes earlier, Axes later, float share)
    {
        Vector3 forward = Vector3.Lerp(earlier.Forward, later.Forward, share);
        return earlier with
        {
            Place = Vector3.Lerp(earlier.Place, later.Place, share),
            Forward = forward.Length() > 0.001f ? Vector3.Normalize(forward) : later.Forward,
        };
    }
}
