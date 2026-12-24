# Marble Run

Roll a marble over a course that hangs in the air, seen from above. A marble that falls off starts again.

**This game is not finished.** There is one test course for trying out how the marble rolls and what it can meet. It has no finish, clock, menus or sounds yet. [The roadmap](../../../docs/ROADMAP.md) says what comes next.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Push the marble | Arrow keys, or W, A, S and D | Left stick or direction buttons |
| Put everything back to the start | R | Top button |
| Read the licenses | F1 | Back button |

Up always pushes the marble up on the screen. The farther you push the stick, the stronger the push.

## What is on the course

| | |
|---|---|
| Green platform | Carries the marble over the gap. It waits for 2 seconds on each side |
| Orange post | A bumper. It pushes back whatever hits it |
| Blue marbles | They lie around until you push them. The larger one is almost three times as heavy as yours |
| Trees and stars | Only to look at. Marbles roll through them |

The shadow of a marble shows how high it is and where it will land. Over a gap there is no ground, so nothing shows a shadow there.

A marble that falls off the course returns: yours to the start, and a blue one to its own place. When a marble gets stuck between a platform and something else, the platform waits until it is free.

## Start the game

There is no download yet. To start it from the source, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/MarbleRun/src
```

## Change the game

| File | What it changes |
|---|---|
| [`feel.json`](../src/data/feel.json) | How the marbles roll and hit each other, and how platforms and bumpers feel to them |
| [`camera.json`](../src/data/camera.json) | The angle, distance and speed of the camera |
| [`look.json`](../src/data/look.json) | The colors, the light, the patterns of the marbles and the kinds of scenery |
| [`courses/test-course.json`](../src/data/courses/test-course.json) | The course |

The ground of a course is a drawing made of text, seen from above:

| Tile | Meaning |
|---|---|
| `2` | Flat ground at height 2 |
| `0^1` | A slope from 0 up to 1. The arrow points uphill: `^` to the far end, `v` to the near end, `<` to the left and `>` to the right |
| `.` | A gap |

A wall goes from one corner of the tiles to another in a straight line. Corners are counted from 0, beginning at the far left.

A course can also have these lists. Leave out the ones that you do not need. Tiles are counted from 0 as well:

| List | What each entry says |
|---|---|
| `bumpers` | The tile that it stands `on`, its `radius` and `height`, and its `kick`: the speed that it gives to a marble |
| `platforms` | Its size in `columns` and `rows` of tiles, its `thickness` and its `path` |
| `looseMarbles` | The tile that it lies `on`, and its `radius` |
| `scenery` | The flat tile that it stands `on`, and its `kind`: one of the names under `scenery` in `look.json`. It never stops a marble |

The `path` of a platform is a list of points. Each one has the `column` and `row` of the platform's far left tile, the `height` of its top, counted like the numbers in the ground, how many `waitSeconds` it stays there, and the `secondsToNext` point. After the last point it goes back to the first one. A platform moves right through the ground and through other platforms, so choose a free way.

In `look.json`, `light` says how the course is lit:

| Value | Meaning |
|---|---|
| `right`, `up` and `near` | Where the light is, seen from the course. The smaller `up` is, the longer the shadows |
| `color` and `strength` | The light itself |
| `ambientColor` and `ambientStrength` | The softer light from everywhere. With more of it, shadows are paler |
| `shadowDistance` | How far from the marble shadows are drawn, in units. Less makes them sharper |

After a change, run the first command to find mistakes. A wall in the air, a start on a slope, a platform inside the ground or an unknown kind of scenery is only found when the game starts, or by the second one:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/MarbleRun
dotnet run --project tools/Shvlchck.Cli -- run games/MarbleRun --steps 60
```
