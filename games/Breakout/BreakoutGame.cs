using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout.Drawing;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout;

/// <summary>Connects the rules of Breakout to the player and to the picture.</summary>
internal sealed class BreakoutGame : Game
{
    private readonly GameData data;
    private readonly Field playingField;
    private readonly FieldCamera mouseCamera;
    private MatchPainter? painter;

    public BreakoutGame(GameData data)
    {
        this.data = data;
        RulesFile rules = data.Read(RulesFile.FileName, RulesFile.Format);
        playingField = new Field(data.Read(FieldFile.FileName, FieldFile.Format), rules);
        mouseCamera = new FieldCamera(playingField);
        Match = new Match(Level.ReadAll(data, rules, playingField), rules, playingField);
    }

    public Match Match { get; }

    /// <summary>Plays one step. Tests use this to play a recording without a window.</summary>
    public void Play(InputState input, float seconds)
    {
        Match.Step(ReadMove(input), seconds);
    }

    protected override void Load(GraphicsDevice graphics)
    {
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        Image picture = Image.FromPng(data.ReadBytes(look.Picture), look.Picture);
        painter = new MatchPainter(look, playingField, graphics.CreateTexture(picture));
    }

    protected override void Update(StepTime time, InputState input)
    {
        Play(input, time.StepSeconds);
    }

    protected override void Draw(Frame frame)
    {
        if (painter is null)
        {
            throw new InvalidOperationException("The engine draws only after loading.");
        }

        painter.Draw(frame, Match);
    }

    private PlayerMove ReadMove(InputState input)
    {
        return new PlayerMove(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            FindMouseTarget(input),
            input.WasPressed("launch"));
    }

    private float? FindMouseTarget(InputState input)
    {
        return input is { HasPointerMoved: true, PointerPosition: { } pointer }
            ? mouseCamera.Fit(input.ScreenSize).ScreenToWorld(pointer, input.ScreenSize)?.X
            : null;
    }
}
