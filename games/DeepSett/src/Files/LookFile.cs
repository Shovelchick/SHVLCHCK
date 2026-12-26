using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>look.json</c>: how everything looks. The pictures themselves come from the art program.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "How everything in the game looks. Sizes and distances are in tiles.", DeepSettJson.Default.LookFile);

    [DataValue("How much of an area should be visible. A window of another shape shows more.")]
    public required ViewLook View { get; init; }

    [DataValue("The color outside the area.")]
    public required Color Outside { get; init; }

    [DataValue("How many pictures of moving water show in one second.", Minimum = 0.1, Maximum = 60)]
    public required float WaterPicturesPerSecond { get; init; }

    [DataValue("The shadow on the ground below the hero. Her pictures come from the art program.")]
    public required ShapesLook HeroShadow { get; init; }

    [DataValue("The enemies.")]
    public required EnemyLooks Enemies { get; init; }

    [DataValue("The people who stand around.")]
    public required VillagersLook Villagers { get; init; }

    [DataValue("The bird that sits on its tile until the hero comes near.")]
    public required HoneyguideLook Honeyguide { get; init; }

    [DataValue("What a toad spits, from the middle of its box on the ground.")]
    public required ShapesLook Spit { get; init; }

    [DataValue("Everything that shows how a fight goes.")]
    public required FightLook Fight { get; init; }

    [DataValue("The boxes that a development key shows.")]
    public required BoxesLook Boxes { get; init; }

    [DataValue("The screen that shows every movement of the hero, for whoever makes the game.")]
    public required AnimationScreenLook AnimationScreen { get; init; }

    [DataValue("The words that show while playing.")]
    public required TextsLook Texts { get; init; }
}

/// <summary>How much of an area should be visible.</summary>
internal sealed record ViewLook
{
    [DataValue("The number of tiles from the left to the right.", Minimum = 1, Maximum = 1000)]
    public required float TilesWide { get; init; }

    [DataValue("The number of tiles from the bottom to the top.", Minimum = 1, Maximum = 1000)]
    public required float TilesHigh { get; init; }

    /// <summary>Says how many pixels of the screen a tile has.</summary>
    public float GetTileSize(ScreenSize screen)
    {
        return MathF.Min(screen.Width / TilesWide, screen.Height / TilesHigh);
    }
}

/// <summary>A picture that is made of plain shapes.</summary>
internal sealed record ShapesLook
{
    [DataValue("The shapes, from the farthest to the nearest. Each one replaces what is behind it, even if it can be seen through.")]
    public required IReadOnlyList<ShapeLook> Shapes { get; init; }
}

/// <summary>One plain shape of a picture.</summary>
internal sealed record ShapeLook
{
    [DataValue("What it is.")]
    public required ShapeKind Kind { get; init; }

    [DataValue("How far its middle is to the right of the feet. To the left it is below 0.", Minimum = -10, Maximum = 10)]
    public required float Right { get; init; }

    [DataValue("How far its lower side is above the feet, or the lower side of the tile. Below them it is below 0.", Minimum = -10, Maximum = 10)]
    public required float Up { get; init; }

    [DataValue("How wide it is.", Minimum = 0.03125, Maximum = 10)]
    public required float Width { get; init; }

    [DataValue("How high it is on the picture.", Minimum = 0.03125, Maximum = 10)]
    public required float Height { get; init; }

    [DataValue("Its color.")]
    public required Color Color { get; init; }
}

/// <summary>How the enemies look.</summary>
internal sealed record EnemyLooks
{
    [DataValue("The rat.")]
    public required EnemyLook Rat { get; init; }

    [DataValue("The boar.")]
    public required EnemyLook Boar { get; init; }

    [DataValue("The toad.")]
    public required EnemyLook Toad { get; init; }

    public EnemyLook Get(EnemyKind kind)
    {
        return kind switch
        {
            EnemyKind.Rat => Rat,
            EnemyKind.Boar => Boar,
            _ => Toad,
        };
    }
}

/// <summary>How one kind of enemy looks.</summary>
internal sealed record EnemyLook
{
    [DataValue("Its animations. The art program makes this file.", FileExtension = ".json")]
    public required string Animations { get; init; }

    [DataValue("Its shadow on the ground, from the middle of the box at its feet.")]
    public required ShapesLook Shadow { get; init; }

    [DataValue("How long its picture takes to turn to the other side, in seconds. The enemy itself already looks there.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsToTurnAround { get; init; }

    [DataValue("How high above the feet the signs show that it warns or is dazed.", Minimum = 0, Maximum = 10)]
    public required float SignUp { get; init; }
}

/// <summary>How the villagers look, and when they talk.</summary>
internal sealed record VillagersLook
{
    [DataValue("The animations of each villager, by the mark of the tile. The art program makes these files.", FileExtension = ".json")]
    public required IReadOnlyDictionary<string, string> Animations { get; init; }

    [DataValue("The shadow on the ground below each of them.")]
    public required ShapesLook Shadow { get; init; }

    [DataValue("How near the hero must be until they turn to her and talk, in tiles.", Minimum = 0, Maximum = 20)]
    public required float TalksWithinTiles { get; init; }

    [DataValue("How far above the lower edge of the tile their feet are, in tiles.", Minimum = 0, Maximum = 1)]
    public required float FeetUp { get; init; }
}

/// <summary>How the honeyguide looks and flies. It does not change what happens to anybody.</summary>
internal sealed record HoneyguideLook
{
    [DataValue("Its animations. The art program makes this file.", FileExtension = ".json")]
    public required string Animations { get; init; }

    [DataValue("Its shadow. It stays on the ground when the bird flies.")]
    public required ShapesLook Shadow { get; init; }

    [DataValue("How near the hero must be until it flies up, in tiles.", Minimum = 0, Maximum = 20)]
    public required float FliesWithinTiles { get; init; }

    [DataValue("How high it flies, in tiles.", Minimum = 0, Maximum = 10)]
    public required float TilesUp { get; init; }

    [DataValue("How far its circle is from its tile, in tiles.", Minimum = 0.1, Maximum = 10)]
    public required float TilesOfCircle { get; init; }

    [DataValue("How long one round takes, in seconds.", Minimum = 0.1, Maximum = 60)]
    public required float SecondsOfRound { get; init; }

    [DataValue("How long it takes to fly up, and to land again, in seconds.", Minimum = 0.02, Maximum = 10)]
    public required float SecondsToRise { get; init; }

    [DataValue("How long its picture takes to turn to the other side, in seconds.", Minimum = 0.01, Maximum = 5)]
    public required float SecondsToTurnAround { get; init; }
}

/// <summary>Everything that shows how a fight goes.</summary>
internal sealed record FightLook
{
    [DataValue("The sign above an enemy that will attack soon.")]
    public required ShapesLook WarningSign { get; init; }

    [DataValue("The sign above an enemy that can do nothing, after a hit or after it ran into a wall.")]
    public required ShapesLook DazedSign { get; init; }

    [DataValue("The color of an enemy that the shovel has just hit.")]
    public required Color HitColor { get; init; }

    [DataValue("How long it has this color, in seconds.", Minimum = 0, Maximum = 5)]
    public required float SecondsOfHitColor { get; init; }

    [DataValue("How long the hero shows and then does not show while she blinks, in seconds each.", Minimum = 0.02, Maximum = 5)]
    public required float SecondsOfBlink { get; init; }

    [DataValue("The color that covers everything at the end of the time in which she lies there beaten.")]
    public required Color BeatenShade { get; init; }

    [DataValue("The hits that she can still take, in the lower left corner of the picture.")]
    public required HitsLook Hits { get; init; }
}

/// <summary>How the hits that the hero can take show.</summary>
internal sealed record HitsLook
{
    [DataValue("One that is left, from the middle of its lower side.")]
    public required ShapesLook Left { get; init; }

    [DataValue("One that is lost.")]
    public required ShapesLook Lost { get; init; }

    [DataValue("How far the first one is from the left edge of the picture.", Minimum = 0, Maximum = 20)]
    public required float Right { get; init; }

    [DataValue("How far they are from the lower edge of the picture.", Minimum = 0, Maximum = 20)]
    public required float Up { get; init; }

    [DataValue("How far one is from the next.", Minimum = 0, Maximum = 20)]
    public required float Distance { get; init; }
}

/// <summary>The kinds of plain shapes.</summary>
[JsonConverter(typeof(DataEnumConverter<ShapeKind>))]
internal enum ShapeKind
{
    Box,
    Oval,
}

/// <summary>The screen that shows each movement of the hero on its own.</summary>
internal sealed record AnimationScreenLook
{
    [DataValue("The color of the ground.")]
    public required Color Ground { get; init; }

    [DataValue("The color of the marks on the ground. They move back below her as she goes, so a foot that slides can be seen.")]
    public required Color Mark { get; init; }

    [DataValue("How large a mark is. They are one tile apart, and as much larger as the large picture.", Minimum = 0.03125, Maximum = 1)]
    public required float MarkSize { get; init; }

    [DataValue("How many marks there are to each side of the large picture.", Minimum = 0, Maximum = 20)]
    public required int MarksAround { get; init; }

    [DataValue("How many times larger than in the game the large picture is.", Minimum = 1, Maximum = 10)]
    public required int Scale { get; init; }

    [DataValue("Where she stands in the large picture.")]
    public required PlaceLook Large { get; init; }

    [DataValue("Where she stands in the four pictures that are as large as in the game: down, right, up and left.")]
    public required IReadOnlyList<PlaceLook> SmallPictures { get; init; }

    [DataValue("How many times slower than usual each speed is, in the order in which they come.")]
    public required IReadOnlyList<int> Slownesses { get; init; }

    [DataValue("How long the end of a movement shows before it begins again, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsAfterEnd { get; init; }

    [DataValue("The line that says what shows. {name}, {frame}, {last}, {slowness} and {moments} become what they are now.")]
    public required string Title { get; init; }

    [DataValue("The help below it.")]
    public required string Help { get; init; }
}

/// <summary>A place on the screen, in tiles from its middle.</summary>
internal sealed record PlaceLook
{
    [DataValue("How far it is to the right. To the left it is below 0.", Minimum = -20, Maximum = 20)]
    public required float Right { get; init; }

    [DataValue("How far it is up. Below the middle it is below 0.", Minimum = -20, Maximum = 20)]
    public required float Up { get; init; }
}

/// <summary>The boxes that decide where everybody can walk, and who hits whom.</summary>
internal sealed record BoxesLook
{
    [DataValue("The color over the box around her feet.")]
    public required Color Hero { get; init; }

    [DataValue("The color over her box while nothing can hurt her.")]
    public required Color SafeHero { get; init; }

    [DataValue("The color over the box of an enemy, and of what a toad spat.")]
    public required Color Enemy { get; init; }

    [DataValue("The color over what hurts her in this moment.")]
    public required Color Attack { get; init; }

    [DataValue("The color over the ground that her shovel would hit.")]
    public required Color Swing { get; init; }

    [DataValue("The color over the same ground while the blade hits.")]
    public required Color HittingSwing { get; init; }

    [DataValue("The color over every solid tile.")]
    public required Color Solid { get; init; }
}

/// <summary>The words that show while playing.</summary>
internal sealed record TextsLook
{
    [DataValue("The font.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The height of a line of text.", Minimum = 0.1, Maximum = 5)]
    public required float LineHeight { get; init; }

    [DataValue("The distance between a text and the edges of its panel, and between the panel and the edge of the picture.", Minimum = 0, Maximum = 5)]
    public required float Margin { get; init; }

    [DataValue("The color of the panel behind a text.")]
    public required Color Panel { get; init; }

    [DataValue("The color of the help and of short notices.")]
    public required Color Color { get; init; }

    [DataValue("The color of a mistake in a data file.")]
    public required Color MistakeColor { get; init; }

    [DataValue("The help. Players see it too.")]
    public required string Help { get; init; }

    [DataValue("More help, about the keys for whoever makes the game. An exported game does not show it.")]
    public required string DevelopmentHelp { get; init; }

    [DataValue("The words that show while she lies there beaten.")]
    public required string Beaten { get; init; }

    [DataValue("The words that show when no enemy is left.")]
    public required string AllEnemiesBeaten { get; init; }

    [DataValue("The notice after the data files were read again.")]
    public required string DataWasReadAgain { get; init; }

    [DataValue("How long this notice shows, in seconds.", Minimum = 0.1, Maximum = 60)]
    public required float NoticeSeconds { get; init; }
}
