using System.Numerics;
using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Art;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests.Art;

/// <summary>The pictures of the hero come from text files, so a change by hand would be lost the next time.</summary>
public sealed class HeroArtTests
{
    private const string Command = "dotnet run --project games/DeepSett/art -- games/DeepSett";

    /// <summary>Another processor can round a place a tiny bit differently, and a pixel at an edge then changes.</summary>
    private const double SmallShareOfPixels = 0.0005;

    private static readonly Lazy<PersonSheets> Hero = new(DrawHero);

    [Theory]
    [InlineData("hero")]
    [InlineData("hero-actions")]
    public void ThePictureMatchesTheTextFiles(string sheet)
    {
        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        Image saved = Image.Load(data, $"art/{sheet}.png");
        Image drawn = Hero.Value.Sheets[sheet].Picture;
        Assert.True((drawn.Width, drawn.Height) == (saved.Width, saved.Height), $"The size of art/{sheet}.png is old. Run:\n{Command}");

        int differentPixels = ListPixels(drawn).Zip(ListPixels(saved)).Count(pair => pair.First != pair.Second);

        double share = (double)differentPixels / (drawn.Width * drawn.Height);
        Assert.True(share <= SmallShareOfPixels, $"art/{sheet}.png does not match the text files in {differentPixels} pixels. Run:\n{Command}");
    }

    [Theory]
    [InlineData("hero")]
    [InlineData("hero-actions")]
    public void TheAnimationsMatchTheTextFiles(string sheet)
    {
        string path = Path.Combine(FindGameFolder(), "src", "data", "animations", $"{sheet}.json");
        string saved = File.ReadAllText(path).ReplaceLineEndings("\n");

        Assert.True(
            AnimationText.Write(Hero.Value.Sheets[sheet], sheet) == saved, $"animations/{sheet}.json does not match the text files. Run:\n{Command}");
    }

    /// <summary>A shovel that is cut off at the edge of a frame looks broken.</summary>
    [Theory]
    [InlineData("hero")]
    [InlineData("hero-actions")]
    public void NoFrameTouchesItsEdge(string sheet)
    {
        FrameSize frame = Hero.Value.Puppet.Sheets[sheet];
        Image picture = Hero.Value.Sheets[sheet].Picture;

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                bool isAtEdge = x % frame.Width == 0 || x % frame.Width == frame.Width - 1 || y % frame.Height == 0 || y % frame.Height == frame.Height - 1;

                if (isAtEdge && picture.GetPixel(x, y).Alpha > 0f)
                {
                    Assert.Fail($"Something is cut off at {x}, {y} of art/{sheet}.png.");
                }
            }
        }
    }

    /// <summary>Half see-through pixels at an edge look blurred in pixel art.</summary>
    [Theory]
    [InlineData("hero")]
    [InlineData("hero-actions")]
    public void EveryPixelIsEitherThereOrNot(string sheet)
    {
        Assert.DoesNotContain(ListPixels(Hero.Value.Sheets[sheet].Picture), pixel => pixel.Alpha is not (0f or 1f));
    }

    /// <summary>Every graphics card can load a picture of this size.</summary>
    [Theory]
    [InlineData("hero")]
    [InlineData("hero-actions")]
    public void ThePictureIsNotTooLargeForAGraphicsCard(string sheet)
    {
        const int MostPixels = 8192;
        Image picture = Hero.Value.Sheets[sheet].Picture;

        Assert.InRange(picture.Width, 1, MostPixels);
        Assert.InRange(picture.Height, 1, MostPixels);
    }

    /// <summary>The game finds an animation by the name of its side, so both must count the sides the same way.</summary>
    [Fact]
    public void TheGameKnowsTheSameSides()
    {
        Assert.Equal(View.All.Select(view => view.Name), SeenSide.All.Select(side => side.Name));
        Assert.Equal(View.All.Select(view => view.NearestSide.Name), SeenSide.All.Select(side => side.NearestMain.Name));
    }

    /// <summary>
    /// The ground moves back by the same way with each picture, so a foot on it must do exactly the same, and that from every side.
    /// </summary>
    [Theory]
    [InlineData("walk")]
    [InlineData("run")]
    [InlineData("start-walking")]
    [InlineData("start")]
    public void AFootOnTheGroundDoesNotSlideFromAnySide(string name)
    {
        Motion motion = Hero.Value.Motions[name];
        float pixelsPerFrame = motion.File.PixelsPerFrame!.Value;

        foreach (View view in motion.Views)
        {
            IReadOnlyList<PosedPicture> pictures = new PuppetPlayer(Hero.Value.Puppet, Hero.Value.Motions, view).Play(name);
            Vector2 wayOfGround = -pixelsPerFrame * new SeenSide(view.Index).Way;
            int picturesOnGround = 0;

            for (int frame = 1; frame < pictures.Count; frame++)
            {
                foreach ((PoseChannel height, Func<Skeleton, Vector3> findFoot) in new (PoseChannel, Func<Skeleton, Vector3>)[]
                {
                    (PoseChannel.RightFootY, skeleton => skeleton.RightLeg.Boot.Place),
                    (PoseChannel.LeftFootY, skeleton => skeleton.LeftLeg.Boot.Place),
                })
                {
                    if (GetHeight(frame - 1, height) <= 0.01f && GetHeight(frame, height) <= 0.01f)
                    {
                        picturesOnGround++;
                        Vector2 way = SeeOnGround(findFoot(pictures[frame].Skeleton)) - SeeOnGround(findFoot(pictures[frame - 1].Skeleton));
                        Assert.True(
                            Vector2.Distance(way, wayOfGround) < 0.35f,
                            $"{name}-{view.Name}: in picture {frame}, a foot goes {way} and the ground {wayOfGround}.");
                    }
                }
            }

            Assert.True(picturesOnGround > motion.File.Frames / 4, $"{name}-{view.Name}: a foot is on the ground in only {picturesOnGround} pictures.");

            float GetHeight(int frame, PoseChannel height)
            {
                return motion.GetPose(frame, view.FrontShare)[height];
            }
        }
    }

    /// <summary>
    /// A part that jumps from one place to another between two pictures is what makes a movement look stiff. This also looks at the way
    /// from the last picture to what comes next.
    /// </summary>
    [Fact]
    public void EveryPartMovesALittleWithEachPicture()
    {
        const float MostPixels = 11.5f;
        List<string> jumps = [];

        foreach (Motion motion in Hero.Value.Motions.Values)
        {
            foreach (View view in motion.Views)
            {
                PuppetPlayer player = new(Hero.Value.Puppet, Hero.Value.Motions, view);
                List<PosedPicture> pictures = [.. player.Play(motion.Name)];

                if (motion.File.Repeats)
                {
                    pictures.Add(pictures[0]);
                }
                else if (motion.File.Next is NextMotion next)
                {
                    pictures.Add(player.Play(next.Motion)[next.Frame]);
                }

                for (int index = 1; index < pictures.Count; index++)
                {
                    (string part, float way) = FindLongestWay(pictures[index - 1].Skeleton, pictures[index].Skeleton);

                    if (way > MostPixels)
                    {
                        jumps.Add($"{motion.Name}-{view.Name}: the {part} moves {way:0.0} pixels from picture {index - 1} to {index}.");
                    }
                }
            }
        }

        Assert.True(jumps.Count == 0, string.Join('\n', jumps));
    }

    /// <summary>She stops in the middle of a step, and none of her may jump then.</summary>
    [Fact]
    public void EachStopGoesOnFromItsPlaceInTheStep()
    {
        const float MostPixels = 6f;

        foreach (Gait gait in new[] { HeroMotion.Walk, HeroMotion.Run })
        {
            foreach (View view in View.All)
            {
                PuppetPlayer player = new(Hero.Value.Puppet, Hero.Value.Motions, view);
                IReadOnlyList<PosedPicture> going = player.Play(gait.Name);

                for (int stop = 0; stop < gait.Stops.Count; stop++)
                {
                    PosedPicture last = going[stop * going.Count / gait.Stops.Count];
                    PosedPicture first = player.Play(gait.Stops[stop])[0];
                    (string part, float way) = FindLongestWay(last.Skeleton, first.Skeleton);
                    Assert.True(way < MostPixels, $"{gait.Stops[stop]}-{view.Name}: the {part} jumps by {way:0.0} pixels.");
                }
            }
        }
    }

    [Fact]
    public void AMistakeInAMovementNamesTheFile()
    {
        using TemporaryFolder folder = new();
        CopyHero(folder.FullPath);
        string path = folder.PathTo("motions", "start.json");
        File.WriteAllText(path, File.ReadAllText(path).Replace("\"motion\": \"run\"", "\"motion\": \"nothing\""));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        ShvlchckException exception = Assert.Throws<ShvlchckException>(() => MotionLibrary.Read(data, ["hero", "hero-actions"]));

        Assert.Equal(MotionLibrary.ErrorCode, exception.Code);
        Assert.Contains("motions/start.json", exception.Message, StringComparison.Ordinal);
        Assert.Contains("'nothing'", exception.Message, StringComparison.Ordinal);
    }

    /// <summary>When a record of a text file changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (ColorsFile.Format.CreateSchema(), "games/DeepSett/art/schemas/colors.schema.json"),
            (PuppetFile.Format.CreateSchema(), "games/DeepSett/art/schemas/puppet.schema.json"),
            (MotionFile.Format.CreateSchema(), "games/DeepSett/art/schemas/motion.schema.json"),
            (FigureFile.Format.CreateSchema(), "games/DeepSett/art/schemas/figure.schema.json"),
            (GroundsFile.Format.CreateSchema(), "games/DeepSett/art/schemas/grounds.schema.json"),
            (ThingsFile.Format.CreateSchema(), "games/DeepSett/art/schemas/things.schema.json"));
    }

    private static (string Part, float Way) FindLongestWay(Skeleton from, Skeleton to)
    {
        (string Part, float Way)[] ways =
        [
            ("head", FindWay(skeleton => skeleton.Head.Place)),
            ("hips", FindWay(skeleton => skeleton.Hips.Place)),
            ("right foot", FindWay(skeleton => skeleton.RightLeg.Boot.Place)),
            ("left foot", FindWay(skeleton => skeleton.LeftLeg.Boot.Place)),
            ("right hand", FindWay(skeleton => skeleton.RightArm.Hand)),
            ("left hand", FindWay(skeleton => skeleton.LeftArm.Hand)),
        ];
        return ways.MaxBy(way => way.Way);

        float FindWay(Func<Skeleton, Vector3> find)
        {
            return Vector2.Distance(See(find(from)), See(find(to)));
        }
    }

    /// <summary>Gives where a joint shows in the picture. What is nearer to the viewer shows lower.</summary>
    private static Vector2 See(Vector3 place)
    {
        return new Vector2(place.X, place.Y - (Hero.Value.Puppet.Slant * place.Z));
    }

    /// <summary>Gives where the ground below a joint shows. A heel that lifts moves the ball of the foot up, but not over the ground.</summary>
    private static Vector2 SeeOnGround(Vector3 place)
    {
        return See(place with { Y = 0f });
    }

    private static IEnumerable<Color> ListPixels(Image picture)
    {
        return Enumerable.Range(0, picture.Width * picture.Height).Select(index => picture.GetPixel(index % picture.Width, index / picture.Width));
    }

    private static PersonSheets DrawHero()
    {
        using GameData data = GameData.OpenFolder(Path.Combine(FindGameFolder(), "art", "hero"));
        return PersonSheets.Draw(data);
    }

    private static string FindGameFolder()
    {
        return Path.Combine(SavedSchema.FindRepository(), "games", "DeepSett");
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
