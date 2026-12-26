using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Art;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Spadework.Tests.Art;

/// <summary>The pictures of the hero come from text files, so a change by hand would be lost the next time.</summary>
public sealed class HeroArtTests
{
    private const string Command = "dotnet run --project games/Spadework/art -- games/Spadework";

    /// <summary>Another processor can round a place a tiny bit differently, and a pixel at an edge then changes.</summary>
    private const double SmallShareOfPixels = 0.0005;

    private static readonly Lazy<PuppetSheet> Sheet = new(DrawSheet);

    [Fact]
    public void ThePictureMatchesTheTextFiles()
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        Image saved = Image.Load(data, "art/hero.png");
        Image drawn = Sheet.Value.Sheet.Picture;
        Assert.True((drawn.Width, drawn.Height) == (saved.Width, saved.Height), $"The size of art/hero.png is old. Run:\n{Command}");

        int differentPixels = 0;

        for (int y = 0; y < drawn.Height; y++)
        {
            for (int x = 0; x < drawn.Width; x++)
            {
                differentPixels += drawn.GetPixel(x, y) == saved.GetPixel(x, y) ? 0 : 1;
            }
        }

        double share = (double)differentPixels / (drawn.Width * drawn.Height);
        Assert.True(share <= SmallShareOfPixels, $"art/hero.png does not match the text files in {differentPixels} pixels. Run:\n{Command}");
    }

    [Fact]
    public void TheAnimationsMatchTheTextFiles()
    {
        string path = Path.Combine(FindGameFolder(), "src", "data", "animations", "hero.json");
        string saved = File.ReadAllText(path).ReplaceLineEndings("\n");

        Assert.True(AnimationText.Write(Sheet.Value.Sheet, "hero") == saved, $"animations/hero.json does not match the text files. Run:\n{Command}");
    }

    /// <summary>A shovel that is cut off at the edge of a frame looks broken.</summary>
    [Fact]
    public void NoFrameTouchesItsEdge()
    {
        FrameSize frame = Sheet.Value.Puppet.Frame;
        Image picture = Sheet.Value.Sheet.Picture;

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                bool isAtEdge = x % frame.Width == 0 || x % frame.Width == frame.Width - 1 || y % frame.Height == 0;
                Assert.False(isAtEdge && picture.GetPixel(x, y).Alpha > 0f, $"Something is cut off at {x}, {y} of art/hero.png.");
            }
        }
    }

    /// <summary>Half see-through pixels at an edge look blurred in pixel art.</summary>
    [Fact]
    public void EveryPixelIsEitherThereOrNot()
    {
        Image picture = Sheet.Value.Sheet.Picture;

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                Assert.True(picture.GetPixel(x, y).Alpha is 0f or 1f);
            }
        }
    }

    /// <summary>The ground moves back by the same way with each frame, so a foot on it must do exactly the same.</summary>
    [Theory]
    [InlineData("run")]
    [InlineData("walk")]
    public void AFootOnTheGroundDoesNotSlide(string name)
    {
        Motion motion = Sheet.Value.Motions[name];
        float pixelsPerFrame = motion.File.PixelsPerFrame!.Value;
        int framesOnGround = 0;

        for (int frame = 0; frame < motion.File.Frames; frame++)
        {
            Pose pose = motion.GetPose(frame);
            Pose next = motion.GetPose(frame + 1);

            foreach ((PoseChannel x, PoseChannel y) in new[]
            {
                (PoseChannel.NearFootX, PoseChannel.NearFootY), (PoseChannel.FarFootX, PoseChannel.FarFootY),
            })
            {
                if (pose[y] <= 0.01f && next[y] <= 0.01f)
                {
                    framesOnGround++;
                    Assert.Equal(-pixelsPerFrame, next[x] - pose[x], 0.01f);
                }
            }
        }

        Assert.True(framesOnGround > motion.File.Frames / 4, $"A foot is on the ground in only {framesOnGround} frames.");
    }

    /// <summary>
    /// A part that jumps from one place to another between two frames is what makes an animation look stiff. This also looks at
    /// the way from the last frame to what comes next.
    /// </summary>
    [Fact]
    public void EveryPartMovesALittleWithEachFrame()
    {
        const float MostPixels = 11f;
        IReadOnlyDictionary<string, Motion> motions = Sheet.Value.Motions;
        PuppetPlayer player = new(Sheet.Value.Puppet, motions);
        List<string> jumps = [];

        foreach ((string name, Motion motion) in motions)
        {
            List<PosedPicture> pictures = [.. player.Play(name)];
            PosedPicture? following = motion.File.Repeats ? pictures[0]
                : motion.File.Next is NextMotion next ? player.Play(next.Motion)[next.Frame] : null;

            if (following is not null)
            {
                pictures.Add(following);
            }

            for (int index = 1; index < pictures.Count; index++)
            {
                (string part, float way) = FindLongestWay(pictures[index - 1], pictures[index]);

                if (way > MostPixels)
                {
                    jumps.Add($"{name}: the {part} moves {way:0.0} pixels from frame {index - 1} to {index}.");
                }
            }
        }

        Assert.True(jumps.Count == 0, string.Join('\n', jumps));
    }

    [Fact]
    public void AMistakeInAMovementNamesTheFile()
    {
        string folder = Directory.CreateTempSubdirectory("shvlchck-hero-").FullName;

        try
        {
            CopyHero(folder);
            string path = Path.Combine(folder, "motions", "land.json");
            File.WriteAllText(path, File.ReadAllText(path).Replace("\"motion\": \"stand\"", "\"motion\": \"nothing\""));
            using GameData data = GameData.OpenFolder(folder);

            ShvlchckException exception = Assert.Throws<ShvlchckException>(() => MotionLibrary.Read(data));

            Assert.Equal(MotionLibrary.ErrorCode, exception.Code);
            Assert.Contains("motions/land.json", exception.Message);
            Assert.Contains("'nothing'", exception.Message);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void ACurveGoesThroughItsKeysAndNeverBeyondThem()
    {
        PoseCurve curve = new([new(0f, 0f), new(10f, 5f), new(12f, 5f), new(20f, -3f)], loopFrames: null);

        Assert.Equal([0f, 5f, 5f, -3f, -3f], new[] { -4f, 10f, 12f, 20f, 30f }.Select(curve.GetValue));

        for (float frame = 0f; frame <= 20f; frame += 0.1f)
        {
            Assert.InRange(curve.GetValue(frame), -3.001f, 5.001f);
        }
    }

    /// <summary>When a record of a text file changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (ColorsFile.Format.CreateSchema(), "games/Spadework/art/schemas/colors.schema.json"),
            (FigureFile.Format.CreateSchema(), "games/Spadework/art/schemas/figure.schema.json"),
            (PuppetFile.Format.CreateSchema(), "games/Spadework/art/schemas/puppet.schema.json"),
            (MotionFile.Format.CreateSchema(), "games/Spadework/art/schemas/motion.schema.json"));
    }

    private static (string Part, float Way) FindLongestWay(PosedPicture from, PosedPicture to)
    {
        // The two halves of a turn are mirrored to each other, so the places are compared as they are seen.
        (string Part, float Way)[] ways =
        [
            ("head", FindWay(skeleton => skeleton.Head)),
            ("hips", FindWay(skeleton => skeleton.Hips)),
            ("near foot", FindWay(skeleton => skeleton.NearLeg.Ball)),
            ("far foot", FindWay(skeleton => skeleton.FarLeg.Ball)),
            ("near hand", FindWay(skeleton => skeleton.NearArm.Hand)),
            ("far hand", FindWay(skeleton => skeleton.FarArm.Hand)),
        ];

        // In the middle of a turn, near and far change places.
        return from.IsMirrored == to.IsMirrored ? ways.MaxBy(way => way.Way) : ways[..2].MaxBy(way => way.Way);

        float FindWay(Func<Skeleton, Vector2> find)
        {
            return Vector2.Distance(See(from, find), See(to, find));
        }

        static Vector2 See(PosedPicture picture, Func<Skeleton, Vector2> find)
        {
            Vector2 place = find(picture.Skeleton);
            return picture.IsMirrored ? place with { X = -place.X } : place;
        }
    }

    private static PuppetSheet DrawSheet()
    {
        using GameData data = OpenHero();
        return PuppetSheet.Draw(data);
    }

    private static GameData OpenHero()
    {
        return GameData.OpenFolder(Path.Combine(FindGameFolder(), "art", "hero"));
    }

    private static string FindGameFolder()
    {
        return Path.Combine(SavedSchema.FindRepository(), "games", "Spadework");
    }

    private static void CopyHero(string folder)
    {
        string source = Path.Combine(FindGameFolder(), "art", "hero");

        foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string copy = Path.Combine(folder, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file, copy);
        }
    }
}
