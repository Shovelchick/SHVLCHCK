using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>A title screen with settings, and an empty game behind it.</summary>
internal sealed class MenuGame : Game
{
    private readonly GameData data;
    private readonly MenusFile menus;
    private readonly SettingsKeeper settings;
    private GameDevices? devices;
    private MenuPainter? painter;

    // Null while the game is played.
    private Menu<MenuAction>? menu;

    public MenuGame(GameStart start)
    {
        data = start.Data;
        menus = data.Read("menus.json", MenusFile.Format);
        settings = new SettingsKeeper(
            new SafePlayerFiles(start.PlayerFiles), data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        menu = new Menu<MenuAction>(menus.Title, menus.Style, settings);
    }

    protected override void Load(GameDevices devices)
    {
        this.devices = devices;
        painter = new MenuPainter(menus.Style, Font.Load(data, menus.Style.Font, devices.Graphics), devices.Graphics);
        ApplySettings();
    }

    protected override void Update(StepTime time, InputState input)
    {
        MenuInput menuInput = MenuInput.Read(input);

        if (menu is null)
        {
            // Your game goes on here. Without a menu, only pausing counts.
            if (menuInput.IsPausePressed || menuInput.WasFocusLost)
            {
                menu = new Menu<MenuAction>(menus.Title, menus.Style, settings);
            }

            return;
        }

        switch (menu.Step(menuInput).Chosen)
        {
            case MenuAction.Play:
                menu = null;
                break;

            case MenuAction.Quit:
                devices!.Window.Close();
                break;
        }

        ApplySettings();
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(new Color(0.18f, 0.49f, 0.36f));

        if (menu is not null)
        {
            painter!.Draw(frame, menu);
        }
    }

    protected override void ReportState(GameState state)
    {
        menu?.ReportState(state);
        settings.Current.ReportState(state.AddGroup("settings"));
    }

    private void ApplySettings()
    {
        PlayerSettings current = settings.Current;
        devices!.Mixer.MusicVolume = current.MusicLoudness;
        devices.Mixer.EffectsVolume = current.EffectsLoudness;

        if (devices.Window.IsFullScreen != current.IsFullScreen)
        {
            devices.Window.IsFullScreen = current.IsFullScreen;
        }
    }
}
