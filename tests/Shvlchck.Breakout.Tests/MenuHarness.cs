using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Menus;

namespace Shvlchck.Breakout.Tests;

/// <summary>Uses the real menus without a window. The player's files are in a folder of the test.</summary>
internal sealed class MenuHarness : IDisposable
{
    private const float LongPause = 1f;

    private readonly GameData data = GameData.Open(typeof(BreakoutGame).Assembly);

    public MenuHarness(string playerFolder)
    {
        Menus = data.Read(MenusFile.FileName, MenusFile.Format);
        NewPlayerSettings = data.Read(PlayerSettings.FileName, PlayerSettings.Format);
        PlayerRecords records = new(new SafePlayerFiles(PlayerFiles.InFolder(playerFolder), Warnings), NewPlayerSettings, Menus.HighScores.Count);
        Flow = new GameFlow(new MatchMaker(data), Menus, records);
    }

    public GameFlow Flow { get; }

    public MenusFile Menus { get; }

    public PlayerSettings NewPlayerSettings { get; }

    public StringWriter Warnings { get; } = new();

    public void Dispose()
    {
        data.Dispose();
    }

    /// <summary>Plays one long step. At this size of the screen, a pixel is one unit of the menus.</summary>
    public void Press(MenuInput input)
    {
        ScreenSize screenSize = new((int)Menus.Style.DesignWidth, (int)Menus.Style.DesignHeight);
        Flow.Step(default, input with { ScreenSize = screenSize }, LongPause);
    }

    /// <summary>Goes down to the line with this action, and chooses it.</summary>
    public void Choose(MenuAction action)
    {
        Select(GetIndex(action));
        Press(new MenuInput { IsSelectPressed = true });
    }

    /// <summary>Goes down to the line with this setting, and chooses it.</summary>
    public void Choose(MenuSetting setting)
    {
        Select(setting);
        Press(new MenuInput { IsSelectPressed = true });
    }

    public void Select(MenuSetting setting)
    {
        Select(GetIndex(setting));
    }

    /// <summary>Gives the middle of the line with this action.</summary>
    public Vector2 GetPlace(MenuAction action)
    {
        return Flow.Menu!.GetRow(GetIndex(action)).Center;
    }

    /// <summary>Gives the middle of the line with this setting.</summary>
    public Vector2 GetPlace(MenuSetting setting)
    {
        return Flow.Menu!.GetRow(GetIndex(setting)).Center;
    }

    public MenuBox GetSlider(MenuSetting setting)
    {
        return Flow.Menu!.GetSlider(GetIndex(setting));
    }

    /// <summary>Plays until the match is lost, without moving much.</summary>
    public void LoseGame()
    {
        const int TenMinutes = 60 * 60 * 10;

        for (int step = 0; step < TenMinutes && Flow.Screen == GameScreen.Playing; step++)
        {
            Flow.Step(new PlayerMove(Direction: 1f, IsLaunchPressed: true), default, TestFiles.StepSeconds);
        }

        Assert.Equal(GameScreen.GameLost, Flow.Screen);
    }

    private void Select(int index)
    {
        while (Flow.Menu!.SelectedIndex != index)
        {
            Press(new MenuInput { IsDownPressed = true });
        }
    }

    private int GetIndex(MenuAction action)
    {
        return Flow.Menu!.Screen.Items.Index().First(item => item.Item.Action == action).Index;
    }

    private int GetIndex(MenuSetting setting)
    {
        return Flow.Menu!.Screen.Items.Index().First(item => item.Item.Setting == setting).Index;
    }
}
