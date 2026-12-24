using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout.Drawing;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Games.Breakout.Sounds;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Breakout;

/// <summary>Connects the rules and menus of Breakout to the player, the picture and the sound.</summary>
internal sealed class BreakoutGame : Game
{
    private readonly GameData data;
    private readonly MenusFile menus;
    private readonly MatchMaker matchMaker;
    private readonly Camera camera;
    private readonly MoveReader moveReader;
    private LoadedParts? parts;

    public BreakoutGame(GameStart start)
    {
        data = start.Data;
        menus = data.Read(MenusFile.FileName, MenusFile.Format);
        matchMaker = new MatchMaker(data);
        camera = new Camera { ViewHeight = matchMaker.Field.ViewHeight, MinimumViewWidth = matchMaker.Field.ViewWidth };
        moveReader = new MoveReader(camera);

        PlayerSettings newPlayerSettings = data.Read(PlayerSettings.FileName, PlayerSettings.Format);
        PlayerRecords records = new(new SafePlayerFiles(start.PlayerFiles), newPlayerSettings, menus.HighScores.Count);
        Flow = new GameFlow(matchMaker, menus, records);
    }

    public GameFlow Flow { get; }

    protected override void Load(GameDevices devices)
    {
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        PartPainter painter = new(devices.Graphics.CreateTexture(Image.Load(data, look.Picture)));
        Font font = Font.Load(data, menus.Style.Font, devices.Graphics);
        StatusPainter statusPainter = new(menus.Status, font, matchMaker.Field, Flow.Match.LevelCount);

        parts = new LoadedParts(
            devices.Window,
            new SoundPlayer(data, devices.Mixer, matchMaker.Field),
            new MatchPainter(look, matchMaker.Field, camera, painter, statusPainter),
            new FlowPainter(menus, new MenuPainter(menus.Style, font, devices.Graphics)));

        devices.Window.IsFullScreen = Flow.Records.Settings.Current.IsFullScreen;
        parts.SoundPlayer.Play(Flow);
    }

    protected override void Update(StepTime time, InputState input)
    {
        LoadedParts loaded = GetParts();
        bool wasFullScreen = Flow.Records.Settings.Current.IsFullScreen;
        Flow.Step(moveReader.Read(input), MenuInput.Read(input), time.StepSeconds);
        loaded.SoundPlayer.Play(Flow);

        if (Flow.Records.Settings.Current.IsFullScreen != wasFullScreen)
        {
            loaded.Window.IsFullScreen = !wasFullScreen;
        }

        if (Flow.AreLicensesRequested)
        {
            loaded.Window.ShowLicenses();
        }

        if (Flow.IsQuitRequested)
        {
            loaded.Window.Close();
        }
    }

    protected override void Draw(Frame frame)
    {
        LoadedParts loaded = GetParts();
        loaded.MatchPainter.Draw(frame, Flow.Match, isPlaying: Flow.Screen == GameScreen.Playing);
        loaded.FlowPainter.Draw(frame, Flow);
    }

    protected override void ReportState(GameState state)
    {
        StateReport.Write(state, Flow);
    }

    private LoadedParts GetParts()
    {
        return parts ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What needs the devices, which exist only after loading.</summary>
    private sealed record LoadedParts(
        GameWindow Window, SoundPlayer SoundPlayer, MatchPainter MatchPainter, FlowPainter FlowPainter);
}
