using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout.Drawing;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Games.Breakout.Sounds;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout;

/// <summary>Connects the rules and menus of Breakout to the player, the picture and the sound.</summary>
internal sealed class BreakoutGame : Game
{
    private readonly GameData data;
    private readonly MenusFile menus;
    private readonly MenuLayout layout;
    private readonly MatchMaker matchMaker;
    private readonly Camera camera;
    private readonly MoveReader moveReader;
    private readonly MenuInputReader menuInputReader;
    private LoadedParts? parts;

    public BreakoutGame(GameStart start)
    {
        data = start.Data;
        menus = data.Read(MenusFile.FileName, MenusFile.Format);
        layout = new MenuLayout(menus);
        matchMaker = new MatchMaker(data);
        camera = new Camera { ViewHeight = matchMaker.Field.ViewHeight, MinimumViewWidth = matchMaker.Field.ViewWidth };
        moveReader = new MoveReader(camera);
        menuInputReader = new MenuInputReader(layout);

        SettingsFile newPlayerSettings = data.Read(SettingsFile.FileName, SettingsFile.Format);
        PlayerRecords records = new(start.PlayerFiles, newPlayerSettings, menus.HighScores.Count, Console.Error);
        Flow = new GameFlow(matchMaker, menus, layout, records);
    }

    public GameFlow Flow { get; }

    protected override void Load(GameDevices devices)
    {
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        PartPainter painter = new(devices.Graphics.CreateTexture(Image.Load(data, look.Picture)));
        Font font = Font.Load(data, menus.Font, devices.Graphics);
        StatusPainter statusPainter = new(menus.Status, font, matchMaker.Field, Flow.Match.LevelCount);

        parts = new LoadedParts(
            devices.Window,
            new SoundPlayer(data, devices.Mixer, matchMaker.Field),
            new MatchPainter(look, matchMaker.Field, camera, painter, statusPainter),
            new MenuPainter(menus, layout, font, painter, look.Parts.Plain));

        devices.Window.IsFullScreen = Flow.Records.Settings.IsFullScreen;
        parts.SoundPlayer.Play(Flow);
    }

    protected override void Update(StepTime time, InputState input)
    {
        LoadedParts loaded = GetParts();
        bool wasFullScreen = Flow.Records.Settings.IsFullScreen;
        Flow.Step(moveReader.Read(input), menuInputReader.Read(input), time.StepSeconds);
        loaded.SoundPlayer.Play(Flow);

        if (Flow.Records.Settings.IsFullScreen != wasFullScreen)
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
        loaded.MenuPainter.Draw(frame, Flow);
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
        GameWindow Window, SoundPlayer SoundPlayer, MatchPainter MatchPainter, MenuPainter MenuPainter);
}
