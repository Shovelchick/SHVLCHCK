using System.Numerics;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Makes the pictures that stand on a course.</summary>
internal static class SceneryPictures
{
    /// <summary>Makes one sprite for each entry in the course's list.</summary>
    /// <param name="scenery">What stands on the course.</param>
    /// <param name="look">What each kind of scenery looks like.</param>
    /// <param name="picture">The picture with all kinds on it.</param>
    /// <param name="courseName">The file of the course, for error messages.</param>
    public static Sprite[] Create(IReadOnlyList<Scenery> scenery, SceneryLook look, Texture picture, string courseName)
    {
        // The size of each sprite comes from the look file, so the scale of the sheet does not count.
        SpriteSheet sheet = new(picture, pixelsPerUnit: 1f);
        return [.. scenery.Select((entry, index) => Create(entry, GetKind(entry, index, look, courseName), sheet))];
    }

    /// <summary>Finds a kind that the look file does not have, before the course is played.</summary>
    /// <param name="scenery">What stands on the course.</param>
    /// <param name="look">What each kind of scenery looks like.</param>
    /// <param name="courseName">The file of the course, for error messages.</param>
    public static void CheckKinds(IReadOnlyList<Scenery> scenery, SceneryLook look, string courseName)
    {
        for (int index = 0; index < scenery.Count; index++)
        {
            GetKind(scenery[index], index, look, courseName);
        }
    }

    private static Sprite Create(Scenery entry, SceneryKind kind, SpriteSheet sheet)
    {
        float width = kind.Height * kind.Part.Width / kind.Part.Height;

        return new Sprite(sheet)
        {
            Region = kind.Part.Pixels,
            Position = entry.Place + new Vector3(0f, kind.Above + (kind.Height / 2f), 0f),
            Size = new Vector2(width, kind.Height),
            Facing = kind.Facing,
        };
    }

    private static SceneryKind GetKind(Scenery entry, int index, SceneryLook look, string courseName)
    {
        if (look.Kinds.TryGetValue(entry.Kind, out SceneryKind? kind))
        {
            return kind;
        }

        throw DataMistake.In(
            courseName,
            $"Scenery {index} is '{entry.Kind}', but {LookFile.FileName} has only these kinds of scenery: "
                + $"{string.Join(", ", look.Kinds.Keys)}. Use one of them, or add '{entry.Kind}' to {LookFile.FileName}.");
    }
}
