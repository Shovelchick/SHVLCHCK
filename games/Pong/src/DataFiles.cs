using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Pong;

/// <summary>The contents of <c>rules.json</c>. The unit is the engine's unit, and the middle of the field is 0,0.</summary>
internal sealed record RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<RulesFile> Format { get; } = new(
        "rules", version: 1, "The numbers that change how the game plays.", PongJson.Default.RulesFile);

    [DataValue("The points that win a match.", Minimum = 1, Maximum = 99)]
    public required int WinningScore { get; init; }

    [DataValue("The width of the field. A ball that leaves it at the side is a point.", Minimum = 4, Maximum = 100)]
    public required float FieldWidth { get; init; }

    [DataValue("The height of the field. The ball bounces off its top and bottom.", Minimum = 2, Maximum = 100)]
    public required float FieldHeight { get; init; }

    [DataValue("How far the middle of each paddle is from the middle of the field.", Minimum = 1, Maximum = 50)]
    public required float PaddleDistance { get; init; }

    [DataValue("The width of a paddle.", Minimum = 0.05, Maximum = 10)]
    public required float PaddleWidth { get; init; }

    [DataValue("The height of a paddle.", Minimum = 0.1, Maximum = 100)]
    public required float PaddleHeight { get; init; }

    [DataValue("How far the player's paddle moves in one second.", Minimum = 0.1, Maximum = 1000)]
    public required float PlayerPaddleSpeed { get; init; }

    [DataValue("How far the computer's paddle moves in one second.", Minimum = 0, Maximum = 1000)]
    public required float ComputerPaddleSpeed { get; init; }

    [DataValue("How far beside the ball the computer may aim. More makes it miss more often.", Minimum = 0, Maximum = 100)]
    public required float ComputerAimError { get; init; }

    [DataValue("The width and height of the ball.", Minimum = 0.05, Maximum = 10)]
    public required float BallSize { get; init; }

    [DataValue("How far the ball flies in one second after a serve.", Minimum = 0.1, Maximum = 1000)]
    public required float BallStartSpeed { get; init; }

    [DataValue("How much faster the ball gets with each hit of a paddle.", Minimum = 0, Maximum = 100)]
    public required float BallSpeedGain { get; init; }

    [DataValue("The fastest that the ball can get.", Minimum = 0.1, Maximum = 1000)]
    public required float BallMaxSpeed { get; init; }

    [DataValue("The steepest angle of a serve, from level.", Minimum = 0, Maximum = 75)]
    public required float MaxServeAngleDegrees { get; init; }

    [DataValue("The steepest angle from level at which a paddle sends the ball back.", Minimum = 0, Maximum = 75)]
    public required float MaxBounceAngleDegrees { get; init; }

    [DataValue("How long the ball waits in the middle before it starts.", Minimum = 0, Maximum = 10)]
    public required float SecondsBeforeServe { get; init; }

    [DataValue("How long the winner screen stays before a button can leave it.", Minimum = 0, Maximum = 10)]
    public required float SecondsBeforeLeavingResult { get; init; }
}

/// <summary>The contents of <c>art/look.json</c>: how everything looks.</summary>
internal sealed record LookFile
{
    public const string FileName = "art/look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "How everything in the game looks.", PongJson.Default.LookFile);

    [DataValue("The picture that holds all the parts.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("Where the ball is in the picture.")]
    public required PicturePart BallPart { get; init; }

    [DataValue("Where the plain square is in the picture. Paddles and lines are made of it.")]
    public required PicturePart SquarePart { get; init; }

    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue("The color of the ball.")]
    public required Color BallColor { get; init; }

    [DataValue("The color of the player's paddle and score.")]
    public required Color PlayerColor { get; init; }

    [DataValue("The color of the computer's paddle and score.")]
    public required Color ComputerColor { get; init; }

    [DataValue("The color of the lines of the field.")]
    public required Color LineColor { get; init; }

    [DataValue("The color of titles and messages.")]
    public required Color TextColor { get; init; }

    [DataValue("The color of the small hints.")]
    public required Color HintColor { get; init; }

    [DataValue("The free space around the field.", Minimum = 0, Maximum = 20)]
    public required float FieldMargin { get; init; }

    [DataValue("The width of each dash of the middle line.", Minimum = 0.01, Maximum = 10)]
    public required float DashWidth { get; init; }

    [DataValue("The height of each dash of the middle line.", Minimum = 0.05, Maximum = 10)]
    public required float DashHeight { get; init; }

    [DataValue("The space between two dashes.", Minimum = 0.05, Maximum = 10)]
    public required float DashGap { get; init; }

    [DataValue("The thickness of the line above and below the field.", Minimum = 0.01, Maximum = 10)]
    public required float EdgeHeight { get; init; }

    [DataValue("The font of all texts.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("Where the title is.")]
    public required TextPlace Title { get; init; }

    [DataValue("Where the text under the title is.")]
    public required TextPlace Message { get; init; }

    [DataValue("Where the words of the pause and winner screens are.")]
    public required TextPlace Headline { get; init; }

    [DataValue("Where the small hints are.")]
    public required TextPlace Hint { get; init; }

    [DataValue("Where the computer's score is. The player's is at the same place on the left.")]
    public required TextPlace Score { get; init; }
}

/// <summary>A rectangle in the picture.</summary>
internal sealed record PicturePart
{
    [DataValue("How many pixels it is from the left side of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int X { get; init; }

    [DataValue("How many pixels it is from the top of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int Y { get; init; }

    [DataValue("The width in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Width { get; init; }

    [DataValue("The height in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Height { get; init; }

    [JsonIgnore]
    public PixelRegion Pixels => new(X, Y, Width, Height);
}

/// <summary>Where a text is, and how large.</summary>
internal sealed record TextPlace
{
    [DataValue("The middle of the text. 0 is the middle of the field.", Minimum = -100, Maximum = 100)]
    public required float X { get; init; }

    [DataValue("The top of the first line.", Minimum = -100, Maximum = 100)]
    public required float Top { get; init; }

    [DataValue("The height of each line.", Minimum = 0.05, Maximum = 20)]
    public required float LineHeight { get; init; }
}

/// <summary>The contents of <c>texts.json</c>: every word that the player reads.</summary>
internal sealed record TextsFile
{
    public const string FileName = "texts.json";

    public static DataFormat<TextsFile> Format { get; } = new(
        "texts", version: 1, "Every word that the player reads. The font has only the characters of a US keyboard.", PongJson.Default.TextsFile);

    [DataValue("The name on the title screen.")]
    public required string Title { get; init; }

    [DataValue("How to win. {score} is replaced by the winning score.")]
    public required string Goal { get; init; }

    [DataValue("How to begin.")]
    public required string StartHint { get; init; }

    [DataValue("The controls, on the title screen.")]
    public required string ControlsHint { get; init; }

    [DataValue("The headline of the pause.")]
    public required string Paused { get; init; }

    [DataValue("What can be done in the pause.")]
    public required string PausedHint { get; init; }

    [DataValue("The headline when the player wins.")]
    public required string PlayerWins { get; init; }

    [DataValue("The headline when the computer wins.")]
    public required string ComputerWins { get; init; }

    [DataValue("How to leave the winner screen.")]
    public required string ResultHint { get; init; }
}

/// <summary>The contents of <c>sounds/sounds.json</c>.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "The sounds of the game and how loud each is.", PongJson.Default.SoundsFile);

    [DataValue("The ball hits a paddle.")]
    public required SoundEntry Paddle { get; init; }

    [DataValue("The ball hits the top or bottom.")]
    public required SoundEntry Wall { get; init; }

    [DataValue("The player gets a point.")]
    public required SoundEntry Point { get; init; }

    [DataValue("The computer gets a point.")]
    public required SoundEntry Miss { get; init; }

    [DataValue("The player wins.")]
    public required SoundEntry Win { get; init; }

    [DataValue("The computer wins.")]
    public required SoundEntry Lose { get; init; }
}

/// <summary>One sound.</summary>
internal sealed record SoundEntry
{
    [DataValue("The WAV file.", FileExtension = ".wav")]
    public required string File { get; init; }

    [DataValue("How loud it is, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float Volume { get; init; }
}

/// <summary>The code that .NET generates for reading and writing these files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(RulesFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(TextsFile))]
[JsonSerializable(typeof(SoundsFile))]
internal sealed partial class PongJson : JsonSerializerContext;
