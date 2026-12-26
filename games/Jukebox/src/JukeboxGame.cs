using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Menus;
using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>
/// Plays songs of the Soundtrack Editor, also those that the player drags onto the window, and lets the player change them. It shows
/// where the song is, how loud each layer is and which changes wait.
/// </summary>
internal sealed class JukeboxGame : Game
{
    private readonly GameData data;
    private readonly RandomNumbers random;
    private readonly LookFile look;
    private readonly ButtonsFile buttonsFile;
    private readonly MenusFile menusFile;
    private readonly SafePlayerFiles playerFiles;
    private readonly SettingsKeeper settings;
    private readonly DrawableText drawable;
    private readonly LayerBar[] bars;
    private readonly Camera camera;
    private JukeboxButtons songButtons;
    private Devices? devices;

    public JukeboxGame(GameStart start)
    {
        data = start.Data;
        random = start.Random;
        look = data.Read(LookFile.FileName, LookFile.Format);
        buttonsFile = data.Read(ButtonsFile.FileName, ButtonsFile.Format);
        menusFile = data.Read(MenusFile.FileName, MenusFile.Format);
        MusicFile music = data.Read(MusicFile.FileName, MusicFile.Format);
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        settings = new SettingsKeeper(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        drawable = new DrawableText(Font.Load(data, look.Font, graphics: null));
        Deck = new SongDeck(data, music, look, drawable);
        Menu = new JukeboxMenu(menusFile, music, settings);
        bars = [.. Enum.GetValues<SongLayer>().Select(layer => new LayerBar(layer, look.Bars))];
        camera = new Camera { MinimumViewWidth = look.Width };
        songButtons = CreateSongButtons();
        Buttons = new ButtonPanel(songButtons, buttonsFile.Look, camera);
        Position = Deck.Player.Position;
    }

    /// <summary>The song that plays.</summary>
    public SongDeck Deck { get; }

    public JukeboxMenu Menu { get; }

    /// <summary>Where the song was in the last step.</summary>
    public SongPosition Position { get; private set; }

    /// <summary>What waits for the next beat or bar, as it is written in the picture.</summary>
    public string Waiting { get; private set; } = "";

    public IReadOnlyList<LayerBar> Bars => bars;

    /// <summary>The buttons of the song that plays.</summary>
    public ButtonPanel Buttons { get; private set; }

    protected override void Load(GameDevices gameDevices)
    {
        SpriteSheet plainSquare = CreatePlainSquare(gameDevices.Graphics);
        Font font = Font.Load(data, look.Font, gameDevices.Graphics);
        Font menuFont = Font.Load(data, menusFile.Style.Font, gameDevices.Graphics);
        devices = new Devices(
            gameDevices,
            new SongPainter(look, plainSquare, font),
            new ButtonPainter(buttonsFile, plainSquare, font),
            new MenuPainter(menusFile.Style, menuFont, gameDevices.Graphics));
        ApplySettings();
        gameDevices.Mixer.PlayMusic(Deck.Player);
    }

    protected override void Update(StepTime time, InputState input)
    {
        SongPlayer playerBefore = Deck.Player;
        Deck.Step(time.StepSeconds);
        UseButtonsOrMenu(input);
        PlayDroppedFile(input);

        if (Deck.Player != playerBefore)
        {
            ShowNewSong();
        }

        Position = Deck.Player.Position;
        Waiting = look.WaitingWords.Describe(songButtons.Changes);

        foreach (LayerBar bar in bars)
        {
            bar.Step(Deck.Player.GetLoudness(bar.Layer), time.StepSeconds);
        }
    }

    protected override void Draw(Frame frame)
    {
        Devices loaded = GetDevices();
        frame.Clear(look.Background);
        frame.UseCamera(camera);
        string position = Deck.Player.HasEnded ? look.PositionWords.Ended : look.PositionWords.Describe(Position);
        loaded.SongPainter.Draw(frame, Deck, position, Waiting, bars);
        loaded.ButtonPainter.Draw(frame, Buttons);

        if (Menu.Current is Menu<MenuAction> menu)
        {
            loaded.MenuPainter.Draw(frame, menu);
            loaded.MenuPainter.DrawProblem(frame, playerFiles.Problem, menusFile.PlayerFiles);
        }
    }

    protected override void ReportState(GameState state)
    {
        SongPlayer player = Deck.Player;
        state.Add("song", Deck.Title);
        state.Add("message", Deck.Message);
        state.Add("section", Position.Section.ToString());
        state.Add("bar", Position.Bar);
        state.Add("beat", Position.Beat);
        state.Add("hasEnded", player.HasEnded);
        state.Add("state", player.State);
        state.Add("stinger", player.Stinger?.ToString());
        state.Add("waiting", Waiting);
        state.Add("chosenButton", Buttons.Chosen.Text);
        state.Add("isMenuOpen", Menu.Current is not null);
        Menu.Current?.ReportState(state);
        settings.Current.ReportState(state.AddGroup("settings"));
        state.AddList("layers", bars, (group, bar) =>
        {
            group.Add("name", bar.Layer.ToString());
            group.Add("loudness", player.GetLoudness(bar.Layer));
            group.Add("level", bar.Level);
        });
    }

    /// <summary>Everything except the texts is a rectangle, so one white pixel is the only picture that is needed.</summary>
    private static SpriteSheet CreatePlainSquare(GraphicsDevice graphics)
    {
        Image image = new(1, 1);
        image.SetPixel(0, 0, Color.White);
        return new SpriteSheet(graphics.CreateTexture(image), pixelsPerUnit: 1f);
    }

    /// <summary>A key that opens or closes the menu does nothing else in the same step.</summary>
    private void UseButtonsOrMenu(InputState input)
    {
        MenuInput menuInput = MenuInput.Read(input);

        if (input.WasPressed("show-licenses"))
        {
            GetDevices().Engine.Window.ShowLicenses();
        }

        if (Menu.Current is not null)
        {
            Do(Menu.Step(menuInput));
            ApplySettings();
        }
        else if (menuInput.IsPausePressed)
        {
            Menu.Open();
        }
        else
        {
            Buttons.Step(input);
        }
    }

    private void Do(MenuChoice choice)
    {
        switch (choice.Action)
        {
            case MenuAction.PlaySong:
                Deck.Play(choice.SongIndex);
                break;

            case MenuAction.Licenses:
                GetDevices().Engine.Window.ShowLicenses();
                break;

            case MenuAction.Quit:
                GetDevices().Engine.Window.Close();
                break;
        }
    }

    /// <summary>Only one song can play, so the first of several files counts.</summary>
    private void PlayDroppedFile(InputState input)
    {
        if (input.DroppedFiles.Count > 0)
        {
            Deck.Play(input.DroppedFiles[0]);

            // The menu would cover the name of the song, or the message.
            Menu.Close();
        }
    }

    private void ShowNewSong()
    {
        // The mixer starts it at once, and fades the old one out so quickly that no click is heard.
        GetDevices().Engine.Mixer.PlayMusic(Deck.Player);
        songButtons = CreateSongButtons();
        Buttons = new ButtonPanel(songButtons, buttonsFile.Look, camera);
    }

    private JukeboxButtons CreateSongButtons()
    {
        return new JukeboxButtons(buttonsFile, Deck.Player, random, drawable, Menu.Open);
    }

    /// <summary>The window changes only when the player switches it, because it may refuse.</summary>
    private void ApplySettings()
    {
        PlayerSettings current = settings.Current;
        GameDevices engine = GetDevices().Engine;
        engine.Mixer.MusicVolume = current.MusicLoudness;

        if (engine.Window.IsFullScreen != current.IsFullScreen)
        {
            engine.Window.IsFullScreen = current.IsFullScreen;
        }
    }

    private Devices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Devices(GameDevices Engine, SongPainter SongPainter, ButtonPainter ButtonPainter, MenuPainter MenuPainter);
}
