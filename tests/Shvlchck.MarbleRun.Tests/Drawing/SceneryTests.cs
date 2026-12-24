using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Drawing;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;
using Shvlchck.MarbleRun.Tests.Courses;

namespace Shvlchck.MarbleRun.Tests.Drawing;

/// <summary>Trees and other pictures that stand on a course.</summary>
public sealed class SceneryTests
{
    private static readonly SceneryLook Look = new()
    {
        Picture = "art/none.png",
        Kinds = new Dictionary<string, SceneryKind>
        {
            ["tree"] = new SceneryKind
            {
                Part = new PicturePart { X = 8, Y = 0, Width = 8, Height = 16 },
                Height = 3f,
                Above = 0f,
                Facing = SpriteFacing.Upright,
            },
            ["lamp"] = new SceneryKind
            {
                Part = new PicturePart { X = 0, Y = 0, Width = 8, Height = 8 },
                Height = 1f,
                Above = 0.5f,
                Facing = SpriteFacing.Camera,
            },
        },
    };

    [Fact]
    public void SceneryStandsOnTheMiddleOfItsTileInItsOwnSize()
    {
        Course course = CourseFiles.Create("0 1 2").WithScenery(1, 0, "tree").WithScenery(2, 0, "lamp").Build();

        Sprite[] sprites = CreateSprites(course);

        Assert.Equal(2, sprites.Length);
        Assert.Equal((new Vector3(3f, 2.5f, 1f), new Vector2(1.5f, 3f)), (sprites[0].Position, sprites[0].Size));
        Assert.Equal((new PixelRegion(8, 0, 8, 16), SpriteFacing.Upright), (sprites[0].Region, sprites[0].Facing));
        Assert.Equal((new Vector3(5f, 3f, 1f), new Vector2(1f, 1f)), (sprites[1].Position, sprites[1].Size));
        Assert.Equal(SpriteFacing.Camera, sprites[1].Facing);
    }

    [Fact]
    public void AnUnknownKindSaysWhichOnesThereAre()
    {
        Course course = CourseFiles.Create("0 0").WithScenery(1, 0, "bush").Build();

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => CreateSprites(course));

        Assert.Equal(DataMistake.ErrorCode, error.Code);
        Assert.Contains($"{CourseFiles.FileName}: Scenery 0 is 'bush'", error.Message, StringComparison.Ordinal);
        Assert.Contains("tree, lamp", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(1, "where the ground is not flat")]
    [InlineData(2, "where the ground is not flat")]
    [InlineData(0, "and so is the start")]
    public void SceneryNeedsAFlatTileOfItsOwn(int column, string expectedMessage)
    {
        CourseFile file = CourseFiles.Create("0 0>1 .").WithScenery(column, 0, "tree");

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => file.Build());

        Assert.Contains("Scenery 0 is in column", error.Message, StringComparison.Ordinal);
        Assert.Contains(expectedMessage, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRealGameHasAPictureForAllItsScenery()
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        SceneryLook look = data.Read(LookFile.FileName, LookFile.Format).Scenery;
        Image picture = Image.Load(data, look.Picture);
        RulesFile rules = data.Read(RulesFile.FileName, RulesFile.Format);

        Assert.All(rules.Courses, name =>
            Assert.All(Course.Load(data, name).Scenery, scenery => Assert.Contains(scenery.Kind, look.Kinds.Keys)));
        Assert.All(look.Kinds.Values, kind =>
        {
            Assert.InRange(kind.Part.X + kind.Part.Width, 1, picture.Width);
            Assert.InRange(kind.Part.Y + kind.Part.Height, 1, picture.Height);
        });
    }

    private static Sprite[] CreateSprites(Course course)
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        using HeadlessGame<TextureGame> game = HeadlessGame.Start(_ => new TextureGame(), data: data);
        return SceneryPictures.Create(course.Scenery, Look, game.Game.Picture!, CourseFiles.FileName);
    }

    /// <summary>Runs only to get a texture, which needs no graphics card here.</summary>
    private sealed class TextureGame : Game
    {
        public Texture? Picture { get; private set; }

        protected override void Load(GameDevices devices)
        {
            Picture = devices.Graphics.CreateTexture(new Image(16, 16));
        }

        protected override void Update(StepTime time, InputState input)
        {
        }

        protected override void Draw(Frame frame)
        {
        }
    }
}
