using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Music;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Changes a song while it plays: an enemy comes closer and is beaten, which leaves a treasure behind.</summary>
internal sealed class TreasureGame(GameStart start) : Game
{
    private const float FightDistance = 5f;
    private const float EnemySpeed = 2f;

    private SongPlayer? player;
    private float enemyDistance = 10f;
    private int treasureCount;

    protected override void Load(GameDevices devices)
    {
        player = new SongPlayer(Song.Load(start.Data, "songs/test1.song"), "exploration");
        devices.Mixer.PlayMusic(player);
    }

    protected override void Update(StepTime time, InputState input)
    {
        enemyDistance -= EnemySpeed * time.StepSeconds;
        player!.SetState(enemyDistance < FightDistance ? "combat" : "exploration");

        if (enemyDistance <= 0f)
        {
            enemyDistance = 10f;
            treasureCount++;
            player.PlayStinger(SongStinger.ItemGet, start.Random);
        }
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(enemyDistance < FightDistance ? Color.Black : Color.White);
    }

    protected override void ReportState(GameState state)
    {
        state.Add("treasures", treasureCount);
        state.Add("musicState", player!.State);
        state.Add("nextMusicState", player.NextState);
        state.Add("stinger", player.Stinger?.ToString());
        state.Add("nextStinger", player.NextStinger?.ToString());
    }
}
