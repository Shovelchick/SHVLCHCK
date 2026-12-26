<div align="center">

  <img src="../img/MarbleRun-Cartridge.png" alt="Marble Run" width="346">

</div>


Roll a marble to the finish of a course that hangs in the air, before the time runs out. There are three courses.

## Start the game

1. Download [MarbleRun.zip](../release/MarbleRun.zip). It is for 64-bit Windows 10 or newer.
2. Unpack it, and start `Marble Run.exe`. Nothing needs to be installed.

Windows may warn you, because the game is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

To start it from the source instead, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/MarbleRun/src
```

Your settings and best times are in `%APPDATA%\Shovelchick\marble-run`. Delete a file there to start fresh. A new version of the game keeps them.

## Controls

| | Keyboard | Mouse | Gamepad |
|---|---|---|---|
| Push the marble | Arrow keys, or W, A, S and D | | Left stick or direction buttons |
| Pause, and go on | Escape or P | | Start button |
| Start the course again | R | | Top button |
| Move in a menu | Arrow keys, or W, A, S and D | Move the mouse | Left stick or direction buttons |
| Choose in a menu | Enter or Space | Left button | Bottom button or Start button |
| Change a volume | Left and right | Drag the bar | Left and right |
| Go back in a menu | Escape or Backspace | | Right button |

The game also pauses when you switch to another window, and the clock stands still until you go on.

Up always pushes the marble up on the screen. The farther you push the stick, the stronger the push.

## The goal

- The clock at the top starts with your first push.
- Reach the checkered floor between the two flags before the time is up. Then go on to the next course, or try to be faster.
- A yellow floor with a flag is a checkpoint. It turns green when you reach it.
- If your marble falls off or into the green pit, it returns to the last checkpoint, or to the start. The clock keeps running.
- Any course can be chosen from the start. The list shows your best time for each one, and the game keeps it.
- R starts the course again with all the time and no checkpoints.

| Course | Time | What it is about |
|---|---|---|
| First Roll | 90 seconds | Rolling, braking and turning |
| Moving Ground | 110 seconds | Platforms that carry you, and bumpers |
| The Edge | 120 seconds | Narrow paths without walls |

The settings have the volume of the music and the sounds, full screen, and the licenses.

## What is on the course

| | |
|---|---|
| Green platform | Carries the marble over a pit, up or down. It waits for a moment on each side |
| Orange post | A bumper. It pushes back whatever hits it |
| Blue marbles | They lie around until you push them. A large one is much heavier than yours |
| Trees, rocks and flowers | Only to look at. They stand in the pit and on small islands beside the way |

The shadow of a marble shows how high it is and where it will land.

## Change the game

You need the source for this, because the data is packed inside the downloaded game.

| File | What it changes |
|---|---|
| [`rules.json`](../src/data/rules.json) | Which courses are played and in which order, how long the screen after a finish ignores buttons, and how high above a checkpoint a marble still counts |
| [`courses/first-roll.json`](../src/data/courses/first-roll.json), [`courses/moving-ground.json`](../src/data/courses/moving-ground.json), [`courses/the-edge.json`](../src/data/courses/the-edge.json) | The three courses |
| [`menus.json`](../src/data/menus.json) | The words, colors, sizes and places of all menus |
| [`settings.json`](../src/data/settings.json) | The settings of a new player |
| [`hud.json`](../src/data/hud.json) | The words, colors and sizes of the text while playing |
| [`feel.json`](../src/data/feel.json) | How the marbles roll and hit each other, and how platforms and bumpers feel to them |
| [`camera.json`](../src/data/camera.json) | The angle, distance and speed of the camera |
| [`look.json`](../src/data/look.json) | The colors, the light, the flags, the patterns of the marbles and the kinds of scenery |
| [`effects.json`](../src/data/effects.json) | The dust and sparks: their colors, sizes, number and speed, and how fast the marble has to be for them |
| [`sounds/sounds.json`](../src/data/sounds/sounds.json) | Which sound belongs to what, how loud each one is, and how the rolling follows the speed |
| [`src/sounds`](../src/sounds) | How each sound is made. See [Change a sound](#change-a-sound) |

A course file has a `name`, the `seconds` that the player has, and the ground, which is a drawing made of text, seen from above:

| Tile | Meaning |
|---|---|
| `2` | Flat ground at height 2 |
| `0^1` | A slope from 0 up to 1. The arrow points uphill: `^` to the far end, `v` to the near end, `<` to the left and `>` to the right |
| `.` | A gap |

`pitHeight` makes all ground with that number or a smaller one a pit. A pit shows where the marble must not go, and it gives the platforms and jumps a floor to throw their shadows on. Leave it out for a course without one.

Tiles are counted from 0, beginning at the far left:

| Value | What it says |
|---|---|
| `start` | The flat tile where the marble begins |
| `finish` | The tiles to reach: the far left one that it is `on`, and how many `columns` and `rows` it covers. Without these two it is one tile |
| `checkpoints` | A list of places like the finish, in the order in which the player comes to them |
| `walls` | Straight lines `from` one corner of the tiles `to` another, and their `height` |
| `bumpers` | The tile that each stands `on`, its `radius` and `height`, and its `kick`: the speed that it gives to a marble |
| `platforms` | The size in `columns` and `rows` of tiles, the `thickness` and the `path` |
| `looseMarbles` | The tile that each lies `on`, and its `radius` |
| `scenery` | The flat tile that each stands `on`, and its `kind`: one of the names under `scenery` in `look.json`. It never stops a marble |

A finish or checkpoint needs flat ground of one height, and nothing solid may stand on it.

The `path` of a platform is a list of points. Each one has the `column` and `row` of the platform's far left tile, the `height` of its top, counted like the numbers in the ground, how many `waitSeconds` it stays there, and the `secondsToNext` point. After the last point it goes back to the first one. A platform moves right through the ground and through other platforms, so choose a free way.

In `look.json`, `light` says how the course is lit:

| Value | Meaning |
|---|---|
| `right`, `up` and `near` | Where the light is, seen from the course. The smaller `up` is, the longer the shadows |
| `color` and `strength` | The light itself |
| `ambientColor` and `ambientStrength` | The softer light from everywhere. With more of it, shadows are paler |
| `shadowDistance` | How far from the marble shadows are drawn, in units. Less makes them sharper |

After a change, run the first command to find mistakes. A start on a slope, a finish in the pit, a platform inside the ground or an unknown kind of scenery is only found when the game starts, or by the second one:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/MarbleRun
dotnet run --project tools/Shvlchck.Cli -- run games/MarbleRun --steps 60
```

A best time belongs to the name of the course's file, so it stays when a course gets another `name` or place in the order. After changing a course a lot, delete `best-times.json` in the folder of your settings.

## Change a sound

Each sound has a description with the same name in `src/sounds`, such as `bumper.json`. It says which tones it is made of, how high they are, how long they last and how they fade. After changing one, make the sounds again:

```sh
dotnet run --project tools/Shvlchck.Cli -- sounds games/MarbleRun
```

When only the loudness is wrong, change the `volume` in `sounds.json` instead, which needs no command. In the same file, `rolling` says from which speed on the rolling is heard and how much higher it gets, and `hits` how hard a hit has to be to make a sound.

The scenery, the effects and the icon are drawn by a program in [`art`](../art). After changing it, run this:

```sh
dotnet run --project games/MarbleRun/art -- games/MarbleRun/src/data/art
```

## Test a course

The tests have an [automatic player](../../../tests/Shvlchck.MarbleRun.Tests/CourseCompletionTests.cs) that follows a route through each course. If you change where a course goes, change its route too, or the test fails. Another test looks at every course through the camera and fails when a piece of scenery hides the way.
