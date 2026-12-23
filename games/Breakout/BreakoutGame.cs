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
    private readonly MoveReader moveReader;
    private readonly MenuInputReader menuInputReader;
    private LoadedParts? parts;

    /// <param name="data">The game's data.</param>
    /// <param name="playerFiles">
    /// Where the settings and high scores are, or null to start like a new player and keep nothing. A recorded game needs that
    /// to be the same each time.
    /// </param>
    public BreakoutGame(GameData data, PlayerFiles? playerFiles)
    {
        this.data = data;
        menus = data.Read(MenusFile.FileName, MenusFile.Format);
        layout = new MenuLayout(menus);
        matchMaker = new MatchMaker(data);
        moveReader = new MoveReader(matchMaker.Field);
        menuInputReader = new MenuInputReader(layout);

        SettingsFile newPlayerSettings = data.Read(SettingsFile.FileName, SettingsFile.Format);
        PlayerRecords records = new(playerFiles, newPlayerSettings, menus.HighScores.Count, Console.Error);
        Flow = new GameFlow(matchMaker, menus, layout, records);
    }

    public GameFlow Flow { get; }

    /// <summary>Plays one step. Tests use this to play a recording without a window.</summary>
    public void Play(InputState input, float seconds)
    {
        Flow.Step(moveReader.Read(input), menuInputReader.Read(input), seconds);
    }

    protected override void Load(GameDevices devices)
    {
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        Image picture = Image.FromPng(data.ReadBytes(look.Picture), look.Picture);
        PartPainter painter = new(devices.Graphics.CreateTexture(picture));
        Font font = Font.Load(data, menus.Font, devices.Graphics);
        StatusPainter statusPainter = new(menus.Status, font, matchMaker.Field, Flow.Match.LevelCount);

        parts = new LoadedParts(
            devices.Window,
            new SoundPlayer(data, devices.Sound, matchMaker.Field),
            new MatchPainter(look, matchMaker.Field, painter, statusPainter),
            new MenuPainter(menus, layout, font, painter, look.Parts.Plain));

        devices.Window.IsFullScreen = Flow.Records.Settings.IsFullScreen;
        parts.SoundPlayer.Play(Flow);
    }

    protected override void Update(StepTime time, InputState input)
    {
        LoadedParts loaded = GetParts();
        bool wasFullScreen = Flow.Records.Settings.IsFullScreen;
        Play(input, time.StepSeconds);
        loaded.SoundPlayer.Play(Flow);

        if (Flow.Records.Settings.IsFullScreen != wasFullScreen)
        {
            loaded.Window.IsFullScreen = !wasFullScreen;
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

    private LoadedParts GetParts()
    {
        return parts ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What needs the devices, which exist only after loading.</summary>
    private sealed record LoadedParts(
        GameWindow Window, SoundPlayer SoundPlayer, MatchPainter MatchPainter, MenuPainter MenuPainter);
}
