using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Plays the animations of everything in a level but the hero. It only watches the level and never changes it.</summary>
internal sealed class RoomAnimator
{
    /// <summary>With a few seeds out of time, a row of them moves like a wave.</summary>
    private const int SeedRhythms = 4;

    private readonly RoomRun room;
    private readonly AnimationPlayer[] seeds;
    private readonly AnimationPlayer[] checkpoints;
    private readonly CreatureAnimator[] creatures;

    /// <param name="room">What to watch.</param>
    /// <param name="files">The animations.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public RoomAnimator(RoomRun room, RoomFiles files, int stepsPerSecond)
    {
        this.room = room;
        AnimationSet pieces = files.Pieces.Animations;
        seeds = [.. Enumerable.Range(0, SeedRhythms).Select(_ => new AnimationPlayer(pieces, PieceAnimation.Seed, stepsPerSecond))];
        GoldenEgg = new AnimationPlayer(pieces, PieceAnimation.GoldenEgg, stepsPerSecond);
        Exit = new AnimationPlayer(pieces, PieceAnimation.Exit, stepsPerSecond);
        checkpoints =
            [.. room.Level.Contents.Checkpoints.Select(_ => new AnimationPlayer(pieces, PieceAnimation.Checkpoint, stepsPerSecond))];
        creatures =
        [
            .. room.Creatures.All.Select(creature =>
                new CreatureAnimator(creature, files.Creatures.Sheets[creature.Kind].Animations, stepsPerSecond)),
        ];

        for (int index = 0; index < seeds.Length; index++)
        {
            seeds[index].Play(PieceAnimation.Seed, index * seeds[index].Animation.FrameCount / seeds.Length);
        }
    }

    public AnimationPlayer GoldenEgg { get; }

    public AnimationPlayer Exit { get; }

    public AnimationPlayer GetSeed(int index)
    {
        return seeds[index % seeds.Length];
    }

    public AnimationPlayer GetCheckpoint(int index)
    {
        return checkpoints[index];
    }

    public AnimationPlayer GetCreature(int index)
    {
        return creatures[index].Player;
    }

    /// <summary>Goes on by one step, after the level did.</summary>
    public void Step()
    {
        for (int index = 0; index < room.Events.Current.Count; index++)
        {
            Answer(room.Events.Current[index].Kind);
        }

        StepAll(seeds);
        StepAll(checkpoints);
        GoldenEgg.Step(0f);
        Exit.Step(0f);

        foreach (CreatureAnimator creature in creatures)
        {
            creature.Step();
        }
    }

    private static void StepAll(AnimationPlayer[] players)
    {
        foreach (AnimationPlayer player in players)
        {
            player.Step(0f);
        }
    }

    private void Answer(RoomEventKind kind)
    {
        if (kind == RoomEventKind.CheckpointReached)
        {
            for (int index = 0; index < checkpoints.Length; index++)
            {
                ShowCheckpoint(checkpoints[index], isReached: index == room.CheckpointIndex);
            }
        }
        else if (kind == RoomEventKind.LevelFinished)
        {
            Exit.Play(PieceAnimation.ExitOpening);
        }
    }

    /// <summary>Only the checkpoint that counts has its flag up.</summary>
    private static void ShowCheckpoint(AnimationPlayer player, bool isReached)
    {
        if (isReached)
        {
            player.Play(PieceAnimation.CheckpointRising);
        }
        else if (player.Animation.Name != PieceAnimation.Checkpoint)
        {
            player.Play(PieceAnimation.Checkpoint);
        }
    }
}
