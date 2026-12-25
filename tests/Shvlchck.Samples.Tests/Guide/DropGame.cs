using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Music;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Plays the songs that the player drags onto the window.</summary>
internal sealed class DropGame : Game
{
    private GameDevices? devices;
    private string message = "Drag a song onto the window";

    protected override void Load(GameDevices gameDevices)
    {
        devices = gameDevices;
    }

    protected override void Update(StepTime time, InputState input)
    {
        foreach (DroppedFile file in input.DroppedFiles)
        {
            try
            {
                devices!.Mixer.PlayMusic(new SongPlayer(Song.Load(file)));
                message = "Playing";
            }
            catch (ShvlchckException)
            {
                message = "This file cannot be played";
            }
        }
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(Color.Black);
    }

    protected override void ReportState(GameState state)
    {
        state.Add("message", message);
    }
}
