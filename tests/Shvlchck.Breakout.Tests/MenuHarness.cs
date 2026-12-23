using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>Uses the real menus without a window. The player's files are in a folder of the test.</summary>
internal sealed class MenuHarness : IDisposable
{
    private const float LongPause = 1f;

    private readonly GameData data = GameData.Open(typeof(BreakoutGame).Assembly);
    private readonly MenuLayout layout;

    public MenuHarness(string playerFolder)
    {
        Menus = data.Read(MenusFile.FileName, MenusFile.Format);
        NewPlayerSettings = data.Read(SettingsFile.FileName, SettingsFile.Format);
        layout = new MenuLayout(Menus);
        PlayerRecords records = new(PlayerFiles.InFolder(playerFolder), NewPlayerSettings, Menus.HighScores.Count, Warnings);
        Flow = new GameFlow(new MatchMaker(data), Menus, layout, records);
    }

    public GameFlow Flow { get; }

    public MenusFile Menus { get; }

    public SettingsFile NewPlayerSettings { get; }

    public StringWriter Warnings { get; } = new();

    public void Dispose()
    {
        data.Dispose();
    }

    public void Press(MenuInput input)
    {
        Flow.Step(default, input, LongPause);
    }

    /// <summary>Goes down to the line with this action, and chooses it.</summary>
    public void Choose(MenuAction action)
    {
        Select(action);
        Press(new MenuInput { IsSelectPressed = true });
    }

    public void Select(MenuAction action)
    {
        for (int count = 0; Flow.Menu!.SelectedAction != action; count++)
        {
            Assert.True(count < Flow.Menu.Screen.Items.Count, $"The screen '{Flow.Menu.Screen.Heading}' has no line for {action}.");
            Press(new MenuInput { IsDownPressed = true });
        }
    }

    /// <summary>Gives the middle of the line with this action.</summary>
    public Vector2 GetPlace(MenuAction action)
    {
        return layout.GetRow(Flow.Menu!.Screen, GetIndex(action)).Center;
    }

    public MenuBox GetSlider(MenuAction action)
    {
        return layout.GetSlider(layout.GetRow(Flow.Menu!.Screen, GetIndex(action)));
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

    private int GetIndex(MenuAction action)
    {
        return Flow.Menu!.Screen.Items.Index().First(item => item.Item.Action == action).Index;
    }
}
