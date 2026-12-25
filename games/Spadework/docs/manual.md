# Spadework

A small 2D platformer about a woman with a shovel. It is being built step by step, and this is its first part: one test room in which a plain box runs and jumps. The hero, digging and the levels come later. [The roadmap](../../../docs/ROADMAP.md) says when.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Run | Left and right arrow keys, or A and D | Left stick or direction buttons |
| Jump. Hold the button longer to jump higher | Space, up arrow key or W | Bottom button |
| Drop through a green ledge | Down arrow key or S, and jump | Left stick or direction button down, and jump |
| Read the data files again and go back to the start | F5 | |
| Read the licenses | F1 | Back button |

You can jump up through the green ledges. Everything else is solid.

Three small helps make jumps work that you only just missed:

- You can still jump a moment after you ran off an edge.
- A jump that you press a moment before landing still counts.
- When your head only just hits a corner, you slip past it.

## Start the game

There is no download yet. Run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Spadework/src
```

## Change how it feels

Everything that changes how moving feels is in [`feel.json`](../src/data/feel.json). Leave the game running, change a number, save the file and press F5. The game tells you when something is wrong, and goes on with the old numbers until you correct it. F5 works only while the game is being made, and not in an exported game.

Heights and distances are in tiles, and times in seconds. These are good ones to try first:

| Value | Now | What changes |
|---|---|---|
| `jump.secondsToTop` | 0.38 | Less makes the jump quicker and snappier, more makes it float. The height stays the same |
| `jump.secondsToFall` | 0.32 | Less makes the character heavier on the way down |
| `jump.tilesHigh` | 3.25 | How high a long press jumps. In the test room, the ledge at the top left needs a little more than 3 |
| `jump.shortestTilesHigh` | 1 | How high a tap jumps |
| `run.tilesPerSecond` | 7 | The full speed |
| `run.onGround` and `run.inAir` | 0.06 to 0.2 | How long it takes to speed up, stop and turn. 0 is at once, and more feels like ice |

## Change the room

The room is a drawing made of text, in [`levels/test-room.json`](../src/data/levels/test-room.json). Each character is one tile, and `legend` says what each one is. All rows need the same length, and the start `S` must be there once. F5 reads the room again too.

| Character | Tile |
|---|---|
| `.` | Nothing |
| `#` | Solid ground |
| `=` | A ledge that holds only what comes from above |
| `d` and `b` | A steep slope that goes up to the right, and one that goes up to the left |
| `rR` and `Ll` | A gentle slope that goes up to the right, and one that goes up to the left. Each is two tiles long |
| `S` | The start |

The colors and the words are in [`look.json`](../src/data/look.json). Two commands find mistakes. The first one checks the values in all files, and the second one also reads the room as the game does, and names the line and the column of each mistake:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Spadework
```

```sh
dotnet run --project tools/Shvlchck.Cli -- run games/Spadework --steps 1
```
