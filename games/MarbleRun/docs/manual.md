# Marble Run

Roll a marble over a course that hangs in the air, seen from above. A marble that falls off starts again.

**This game is not finished.** There is one test course for trying out how the marble rolls. It has no finish, clock, menus or sounds yet. [The roadmap](../../../docs/ROADMAP.md) says what comes next.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Push the marble | Arrow keys, or W, A, S and D | Left stick or direction buttons |
| Go back to the start | R | Top button |
| Read the licenses | F1 | Back button |

Up always pushes the marble up on the screen. The farther you push the stick, the stronger the push.

## Start the game

There is no download yet. To start it from the source, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/MarbleRun/src
```

## Change the game

| File | What it changes |
|---|---|
| [`feel.json`](../src/data/feel.json) | How the marble rolls: gravity, push, friction, bouncing, size and highest speed |
| [`camera.json`](../src/data/camera.json) | The angle, distance and speed of the camera |
| [`look.json`](../src/data/look.json) | The colors, the light and the pattern of the marble |
| [`courses/test-course.json`](../src/data/courses/test-course.json) | The course |

The ground of a course is a drawing made of text, seen from above:

| Tile | Meaning |
|---|---|
| `2` | Flat ground at height 2 |
| `0^1` | A slope from 0 up to 1. The arrow points uphill: `^` to the far end, `v` to the near end, `<` to the left and `>` to the right |
| `.` | A gap |

A wall goes from one corner of the tiles to another in a straight line. Corners are counted from 0, beginning at the far left. After a change, run the first command to find mistakes. A wall in the air or a start on a slope is only found when the game starts, or by the second one:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/MarbleRun
dotnet run --project tools/Shvlchck.Cli -- run games/MarbleRun --steps 60
```
