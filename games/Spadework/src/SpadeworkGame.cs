using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework;

/// <summary>Someone runs and jumps through a test room. This class connects the room to the player and the picture.</summary>
internal sealed class SpadeworkGame : Game
{
    private readonly GameData data;
    private readonly bool isExported;
    private readonly int stepsPerSecond;
    private RoomFiles files;
    private Devices? devices;
    private Painters? painters;

    public SpadeworkGame(GameStart start)
    {
        data = start.Data;
        isExported = start.IsExported;
        stepsPerSecond = data.ReadGameFile().StepsPerSecond;
        files = RoomFiles.Read(data, stepsPerSecond);
        Room = new RoomRun(files.Level, files.Feel, stepsPerSecond);
    }

    public RoomRun Room { get; private set; }

    /// <summary>Gets what happened when the data files were read again, for a short time.</summary>
    public Notice? Notice { get; private set; }

    protected override void Load(GameDevices gameDevices)
    {
        Image whitePixel = new(1, 1);
        whitePixel.SetPixel(0, 0, Color.White);
        SpriteSheet plainSquare = new(gameDevices.Graphics.CreateTexture(whitePixel), pixelsPerUnit: 1f);

        devices = new Devices(gameDevices.Window, gameDevices.Graphics, plainSquare);
        painters = CreatePainters(devices, files);
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            GetDevices().Window.ShowLicenses();
        }

        Notice = Notice?.Step();

        // This is only for tuning. The data of an exported game never changes.
        if (!isExported && input.WasPressed("read-data-again"))
        {
            ReadDataAgain();
        }

        Room.Step(new CharacterInput(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            IsJumpPressed: input.WasPressed("jump"),
            IsJumpHeld: input.IsDown("jump"),
            Down: input.GetStrength("move-down")));
    }

    protected override void Draw(Frame frame)
    {
        Painters loaded = GetPainters();

        frame.Clear(files.Look.Tiles.Air);
        frame.UseCamera(loaded.View.Camera);
        loaded.Room.Draw(frame, Room.Level.Map);
        loaded.Character.Draw(frame, Room.Character);

        if (Notice is null)
        {
            loaded.Texts.DrawHelp(frame);
        }
        else
        {
            loaded.Texts.DrawNotice(frame, Notice);
        }
    }

    protected override void ReportState(GameState state)
    {
        PlatformerCharacter character = Room.Character;
        state.Add("room", Room.Level.Name);
        state.Add("feet", character.Feet);
        state.Add("speed", character.Speed);
        state.Add("isOnGround", character.IsOnGround);
        state.Add("facesRight", character.FacesRight);
        state.Add("falls", Room.FallCount);
        state.Add("notice", Notice?.Text);
    }

    private Painters CreatePainters(Devices loaded, RoomFiles newFiles)
    {
        // The font comes first, because it is the only one that can fail. It stays when it is still the same one.
        string fontName = newFiles.Look.Texts.Font;
        Font font = painters is not null && fontName == files.Look.Texts.Font ? painters.Font : Font.Load(data, fontName, loaded.Graphics);

        RoomView view = new(newFiles.Look.View, newFiles.Level.Map);

        return new Painters(
            view,
            new RoomPainter(newFiles.Look.Tiles, loaded.Graphics),
            new CharacterPainter(newFiles.Look.Character, newFiles.Feel.Size, loaded.PlainSquare),
            new TextPainter(newFiles.Look.Texts, font, loaded.PlainSquare, view, isExported),
            font);
    }

    /// <summary>Uses the data files as they are now. With a mistake in them, the game goes on with what it had.</summary>
    private void ReadDataAgain()
    {
        try
        {
            RoomFiles newFiles = RoomFiles.Read(data, stepsPerSecond);
            Painters newPainters = CreatePainters(GetDevices(), newFiles);

            GetPainters().Room.Dispose();
            painters = newPainters;
            files = newFiles;
            Room = new RoomRun(files.Level, files.Feel, stepsPerSecond);

            int noticeSteps = (int)MathF.Ceiling(files.Look.Texts.NoticeSeconds * stepsPerSecond);
            Notice = new Notice(files.Look.Texts.DataWasReadAgain, IsMistake: false, noticeSteps);
        }
        catch (Exception exception) when (exception is ShvlchckException or IOException or UnauthorizedAccessException)
        {
            // An editor that is still saving a file can make it impossible to read for a moment.
            Notice = new Notice(exception.Message, IsMistake: true);
        }
    }

    private Devices GetDevices()
    {
        return devices ?? throw CreateNotLoadedError();
    }

    private Painters GetPainters()
    {
        return painters ?? throw CreateNotLoadedError();
    }

    private static InvalidOperationException CreateNotLoadedError()
    {
        return new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading, and stays until the end.</summary>
    private sealed record Devices(GameWindow Window, GraphicsDevice Graphics, SpriteSheet PlainSquare);

    /// <summary>What depends on the data files, so it is made again when they are read again.</summary>
    private sealed record Painters(RoomView View, RoomPainter Room, CharacterPainter Character, TextPainter Texts, Font Font);
}
