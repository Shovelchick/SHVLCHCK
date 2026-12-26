<div align="center">

  <img src="../img/Spadework-Cartridge.png" alt="Spadework" width="346">

</div>


A small 2D platformer about a woman with a shovel. It has three levels with loose earth to dig, moving platforms, spikes, three kinds of creatures, seeds, checkpoints and an exit, and each hides a golden egg. It has menus, sounds, small effects, kept progress and a song that follows what happens.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Run | Left and right arrow keys, or A and D | Left stick or direction buttons |
| Jump. Hold the button longer to jump higher | Space, up arrow key or W | Bottom button |
| Dig in front of her | X or J | Left button |
| Dig below her | Down arrow key or S, and dig | Left stick or direction button down, and dig |
| Drop through a wooden ledge or platform | Down arrow key or S, and jump | Left stick or direction button down, and jump |
| Pause | Escape or P | Start button |
| Start the level again | R | In the pause menu |
| Choose in a menu | Arrow keys or WASD, or the mouse | Left stick or direction buttons |
| Take the chosen line | Enter, Space or a click | Bottom button or Start button |
| Go back in a menu | Escape or Backspace | Right button |
| Read the data files again and go back to the start | F5 | |
| See each animation on its own, and go back | F6 | |
| Go to the next level, also to the two test levels | F7 | |
| Read the licenses | F1 | Back button |

You can jump up through the wooden ledges. The brown ground with grass on it and the light, loose earth are solid. Trees, bushes and other plants are only there to look nice.

Three small helps make jumps work that you only just missed:

- You can still jump a moment after you ran off an edge.
- A jump that you press a moment before landing still counts.
- When your head only just hits a corner, you slip past it.

## The menus

The game starts at the title screen. **Play** shows the levels. A level opens when the one before it is finished, and a level that you finished shows its most seeds and whether you ever had its golden egg.

While you play, Escape, P or the Start button pauses, and so does switching to another window. The pause menu can go on, start the level again, open the settings, or leave to the levels or the title screen. **Settings** has the volume of the music, the volume of the sounds, full screen and the licenses.

Finished levels and settings are kept in `%APPDATA%\Shovelchick\spadework` on Windows and in `~/Library/Application Support/Shovelchick/spadework` on a Mac. Delete `progress.json` there to start the levels anew. A level counts as finished when she reaches its door, so seeds from a try that you leave early do not count.

## The levels

| Level | What it is like |
|---|---|
| Meadow | Running, jumping and digging, without enemies |
| Millrace | Moving platforms, spikes, beetles, frogs and bees |
| Summit | The hard one, with a little of everything |

Reach the door at the end of a level. A moment later the results show, with the next level, this one again, or the list of levels. After Summit comes the list.

## What there is

The line at the bottom says how many hits you have left, how many seeds you have, and whether you found the golden egg.

| Thing | What it does |
|---|---|
| Loose earth, light and full of clods | Her shovel removes one tile at a time, in front of her or below her. In front, she takes the tile at her chest first, and then the one at her feet. It stays away until the level starts again |
| Hard ground | Never breaks |
| Seeds | Collect them by touching them. Some are inside loose earth |
| Golden egg | Each level hides one |
| Moving platforms | They carry her. Like a ledge, they hold only what comes from above, so they never push or crush her |
| Spikes | Hurt |
| Beetle | Walks to and fro and turns at edges and walls |
| Frog | Sits, crouches and hops to and fro. When it crouches, it is about to hop |
| Bee | Flies in a flat loop |
| Pole with a flag | A checkpoint. The flag goes up when she touches it, and she comes back to the last one that she touched |
| Door | The exit. The level is finished |

- **Jump on a creature** to remove it. She bounces off it, and higher when you hold jump. Touching it in any other way hurts.
- **After a hit** she is thrown back and blinks. While she blinks, nothing else hurts her.
- **After three hits or one fall** she is back at the last checkpoint with all her hits. What she dug, collected and removed stays that way.
- **Digging takes a moment.** Until the blade hits, a jump calls it off. When you hold the button, she digs on.
- **No hole in the three levels is too deep to leave.** In a level of your own that can happen. R, or **Start again** in the pause menu, starts it again, with all its earth and seeds.

## Start the game

**To play it on Windows,** download [`Spadework.zip`](../release/Spadework.zip), unpack it and start `Spadework.exe`. It needs nothing else. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning that may come up. There is no version for Macs yet.

**To work on it,** run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Spadework/src
```

## Change the menus

The texts, colors and places of the menus are in [`menus.json`](../src/data/menus.json). `finishedLevel` is the line beside a finished level, and `{seeds}`, `{allSeeds}` and `{goldenEgg}` stand for its results. `secondsBeforeResults` is how long she stands at the door before the results show, and `secondsBeforeChoosing` how long they ignore the buttons, so that a late jump does not skip them. [`settings.json`](../src/data/settings.json) has the settings of a new player.

## Change the sounds

Each sound is made from a short text file in [`games/Spadework/src/sounds`](../src/sounds), such as [`dig.json`](../src/sounds/dig.json). After a change, run this in the folder of the repository:

```sh
dotnet run --project tools/Shvlchck.Cli -- sounds games/Spadework
```

Then press F5 in the game. How loud each one plays is in [`data/sounds/sounds.json`](../src/data/sounds/sounds.json). `secondsBetweenSteps` is the least time between two footsteps, and `stepPitchRange` how much they differ from each other.

| When | File |
|---|---|
| A foot touches the ground while she walks or runs | `step` |
| She jumps, and lands | `jump` and `land` |
| She swings the shovel | `swing` |
| Loose earth breaks, or the shovel hits hard ground | `dig` or `clank` |
| She jumps on a creature | `stomp` |
| A hit, the third hit, and a fall | `hurt`, `beaten` and `fall` |
| A seed, the golden egg, a checkpoint and the door | `seed`, `egg`, `checkpoint` and `exit` |
| Another line of a menu, and taking one | `menu-move` and `menu-select` |

## Change the music

The song is [`spadework.song`](../src/data/songs/spadework.song), a project of the [Soundtrack Editor](https://github.com/SHVLCHCK/SHVLCHCK_SNDTRKEDTR). To change it there, open a copy whose name ends in `.SHVLCHCK_SNDTRK_project`, save it, and copy it back over `spadework.song`. How it follows the game is in [`music.json`](../src/data/music.json). F5 reads both again and starts the song anew.

| When | State of the song |
|---|---|
| Nothing special, and in the title and the list of levels | `exploration` |
| A creature is near. Drums and a running line join in | `combat` |
| She can take only one more hit. The tune is gone and the rest is muffled | `low health` |
| She is at the door. The song plays its last bars and ends, and starts again with the next level or in a menu | `finished` |

When several fit, the lower one in this table counts. A new state begins with the next bar, which takes up to two seconds. Short tunes play over the song for the golden egg, a checkpoint, a hit, the third hit and the door.

| Value | Now | What changes |
|---|---|---|
| `volume` | 0.8 | How loud the music is in a level. If it covers the sounds, try 0.6 |
| `menuVolume` | 0.5 | How loud it is behind the title, the pause and the other menus |
| `enemyNear.tilesToEachSide` and `tilesUpAndDown` | 8 and 4 | How near a creature has to be |
| `secondsBeforeCalm` | 3 | How long no creature must be near before the music gets calm again |
| `nearlyBeatenHitsLeft` | 1 | With how many hits left the music gets muffled. 0 is never |
| `states` | | Which state of the song belongs to what |
| `stingers` | | Which short tune plays for what. Take a line out for no tune |

The sliders of the player come on top. They start at 60 for the music and 80 for the sounds, in [`settings.json`](../src/data/settings.json), and only new players get other numbers from there. The music never changes the game.

## Change the dust and sparks

[`effects.json`](../src/data/effects.json) says what flies when something happens: how many little squares, their size in pixels of the art, their colors, how long they live, and how fast they fly and fall. `mostAtOnce` limits them all, and 0 turns them off. `dustFromTilesPerSecond` is how fast she must run to raise dust with her feet. F5 reads the file again.

## Change how it feels

The pictures of the hero only follow what the controls do, so they never delay a jump or a turn. Everything that changes how moving feels is in [`feel.json`](../src/data/feel.json). Leave the game running, change a number, save the file and press F5. The game tells you when something is wrong, and goes on with the old numbers until you correct it. F5 works only while the game is being made, and not in an exported game.

Heights and distances are in tiles, and times in seconds. These are good ones to try first:

| Value | Now | What changes |
|---|---|---|
| `jump.secondsToTop` | 0.38 | Less makes the jump quicker and snappier, more makes it float. The height stays the same |
| `jump.secondsToFall` | 0.32 | Less makes the character heavier on the way down |
| `jump.tilesHigh` | 3.25 | How high a long press jumps. In the test room, the ledge at the top left needs a little more than 3 |
| `jump.shortestTilesHigh` | 1 | How high a tap jumps |
| `run.tilesPerSecond` | 7 | The full speed |
| `run.onGround` and `run.inAir` | 0.06 to 0.2 | How long it takes to speed up, stop and turn. 0 is at once, and more feels like ice |

## Change the rules

The numbers for digging, hits and touching things are in [`rules.json`](../src/data/rules.json). F5 reads them again:

| Value | Now | What changes |
|---|---|---|
| `digging.secondsUntilHitInFront` and `secondsUntilHitBelow` | 0.2 and 0.23 | Less makes digging quicker. The moment `dig` in `dig-front.json` and `dig-below.json` of the hero's motions should then be at the same time, or the earth breaks before the blade reaches it in the picture |
| `digging.secondsAfterHit` | 0.18 | How long it takes until she can dig again |
| `digging.reachTiles` | 0.85 | How far in front of her the shovel reaches |
| `hits.mostHits` | 3 | How many hits send her back |
| `hits.secondsSafe` | 1.3 | How long nothing hurts after a hit |
| `stomping.bounceTilesHigh` and `bounceTilesHighWithJump` | 1.4 and 3.25 | How high she bounces off a creature, and how high when jump is held |
| `touching` | | How large each thing is for touching. The area of the spikes is smaller than their picture, which is kinder |

The creatures are in [`creatures.json`](../src/data/creatures.json): their sizes and speeds, how high and far the frog hops, and how large the loop of the bee is. For example, `beetle.tilesPerSecond` is 1.5, and 3 makes the beetles twice as fast. Their legs keep up by themselves.

## Change the camera

The camera waits while she moves only a little, looks ahead to the side that she runs to, and stays calm while she jumps. It never shows anything outside the level. Distances are in tiles. Its values are in [`camera.json`](../src/data/camera.json), and F5 reads them again:

| Value | Now | What changes |
|---|---|---|
| `lookAhead.distance` | 4 | How far the view goes ahead of her. 0 keeps her in the middle |
| `lookAhead.secondsBehind` | 0.4 | More makes the view swing over more slowly when she turns |
| `waitingArea.width` | 1.5 | How far she can go back and forth before the view moves |
| `waitingArea.up` | 3.75 | How high she can jump before the view follows. Keep it above `jump.tilesHigh`, or the view moves with each high jump |
| `waitingArea.down` | 0.5 | How far she can fall before the view follows |
| `heightAboveFeet` | 1.5 | More shows more of what is above her |
| `secondsBehind` and `secondsBehindInHeight` | 0.15 and 0.3 | More is softer, and 0 is stiff |
| `edgeSpace` | 3 | How near she can come to the edge of the picture in a long fall |

## See each animation

Press F6 while the game runs. The screen shows one animation enlarged, and the same picture in the size of the game, facing left. The marks in the ground move as fast as she runs, so a foot that slides would show. The line at the top names the animation, its frame, the speed, and moments such as `foot-down`.

| Key | What it does |
|---|---|
| Left and right | Another animation |
| Space | Pause and go on |
| Comma and period | One frame back or forward |
| Down | Full speed, a quarter and a twelfth |
| F5 | Read the pictures and all other data again |
| F6 | Back to the level |

An exported game does not have this screen.

## Change how she looks and moves

Nobody drew her frames one by one. She is a puppet, described in text files in [`games/Spadework/art/hero`](../art/hero), and a program draws every frame from them:

| File | What is in it |
|---|---|
| `colors.json` | The four tones of each material, such as `hair` and `shirt`, the outline, and where the light comes from |
| `puppet.json` | The length and thickness of each part, the shapes of the head and the shovel, and how strongly the hair and the shovel swing |
| `motions/*.json` | One movement each, as a few key poses. The program works out the frames between them |

After a change, run this in the folder of the repository. It takes a few seconds:

```sh
dotnet run --project games/Spadework/art -- games/Spadework
```

When the game is open, press F5 in it to see the new pictures.

**A color:** in `colors.json`, change for example `"middle": "#8a7566"` under `shirt`. `middle` is the main tone, `light` and `dark` are the sides toward the light and away from it, and `line` is the thin line where the part covers another one.

**A pose:** in `motions/run.json`, for example, each entry of `keys` is a key pose, and `at` is its frame. An entry names only what it changes.

| Value | What it means |
|---|---|
| `hips` | The place of the hips in pixels. `y` is the height above the ground, so a lower number bends the knees more |
| `lean`, `curl` and `headTilt` | How far the body leans forward, how round the back is, and how far the head looks up, in degrees |
| `nearFoot` and `farFoot` | The place of the ball of each foot, and how far the foot is tilted. The knees follow by themselves. The near one is closer to you |
| `nearArm` and `farArm` | How far the arm swings forward, and how far the elbow is bent, in degrees |
| `shovel` | Its place and angle |
| `turn` | How far she turns to you, in degrees. 0 is from the side and 90 is from the front |

A foot with `"planted": true` moves back exactly as fast as the ground. Keep the way between two such keys at `pixelsPerFrame` for each frame, or a test says that the foot slides.

`src/data/art/hero.png` and `src/data/animations/hero.json` are made by the program, so do not change them by hand. A test compares them with the text files.

When which animation shows is in [`hero.json`](../src/data/hero.json). Nothing there changes how she moves.

## Change the creatures and things

The beetle, the frog, the bee, the seeds, the golden egg, the spikes, the platforms, the checkpoint and the door are in [`games/Spadework/art/pieces`](../art/pieces). `colors.json` has their colors, such as `shell` for the beetle. In the other files, `parts` has the shapes that a figure is made of, in pixels, and `motions` says how each part moves, with a few keys. Run the same command as for the hero, and press F5 in the game.

## Change how the world looks

A program draws the ground, the plants and the background too, from text files in [`games/Spadework/art/world`](../art/world):

| File | What is in it |
|---|---|
| `colors.json` | The four tones of each material, and where the light comes from |
| `tiles.json` | The sizes of the stones, the grass, the clods in the loose earth and the planks |
| `decorations.json` | The shapes of the trees, bushes, flowers and other plants |
| `background.json` | The hills, trees, clouds and the sky behind the level, in two pictures |

**A color:** in `colors.json`, change for example `"middle": "#558f43"` under `grass`. As with the hero, `middle` is the main tone, `light` and `dark` are toward the light and away from it, and `line` is the thin line around things. These are good ones to try first:

| Material | What it is |
|---|---|
| `grass`, `earth` and `stone` | The hard ground |
| `looseEarth` and `pebble` | The loose earth |
| `plank` and `iron` | The ledges |
| `leaf` and `bark` | Trees and bushes |
| `sky` | The sky, from `light` at the horizon to `line` at the top |
| `farthestHills`, `farHills` and `nearHills` | The three rows of hills |

Then run the same command as for the hero, and press F5 in the game:

```sh
dotnet run --project games/Spadework/art -- games/Spadework
```

The program writes `src/data/art/tiles.png`, `far.png`, `near.png` and `src/data/tiles/world.json`, so do not change those by hand. It also writes `icon.png`, the icon of the game, whose shapes and colors are in [`IconArt.cs`](../art/IconArt.cs). A test compares them with the text files. Other tests make sure that the hero stands out against the background, and that loose earth is much brighter than hard ground.

The game chooses the edges of each tile from its neighbors, and where the plants grow. How often each plant grows is under `decorations` in [`look.json`](../src/data/look.json), where a `chance` of 0.1 is one in ten places. F5 is enough for that.

## Change a level

[`levels.json`](../src/data/levels.json) lists the levels. `levels` has the ones that players get, in their order: the game starts with the first one, and after each one comes the next. `testLevels` has levels for trying things out. F7 goes through all of them, and an exported game does not have this key.

A level is a drawing made of text, such as [`levels/meadow.json`](../src/data/levels/meadow.json). Each character is one tile, and `legend` says what each one is. All rows need the same length, and the start `S` and the exit `E` must each be there once. F5 reads the levels again too.

| Character | Tile |
|---|---|
| `.` | Nothing |
| `#` | Solid ground |
| `%` | Loose earth. It is solid too, and always a whole tile |
| `=` | A ledge that holds only what comes from above |
| `d` and `b` | A steep slope that goes up to the right, and one that goes up to the left |
| `rR` and `Ll` | A gentle slope that goes up to the right, and one that goes up to the left. Each is two tiles long |
| `S` | The start |
| `o` | A seed |
| `s` | Loose earth with a seed in it |
| `G` | Loose earth with the golden egg in it. A level can have only one egg |
| `^` | Spikes, on solid ground |
| `C` | A checkpoint |
| `E` | The exit |
| `B`, `F` and `V` | A beetle, a frog and a bee |
| `H`, `U`, `W`, `N` and `T` | Moving platforms, called `ferry`, `lift`, `raft`, `barge` and `hoist` in `platforms` |

Draw a moving platform where it begins, with its character as often side by side as it is wide. The part `platforms` of the file says how each one moves: `tilesRight` and `tilesUp` are the way to the other end, and `secondsOneWay` and `secondsWaiting` the times. For another platform, give a new character a mark in `legend`, such as `"K": { "shape": "empty", "mark": "cart" }`, and add `cart` to `platforms`. The whole way must be in the air and inside the map. If not, the game names the platform and its place in the file.

The tests play each of the three levels along a way of their own, in `LevelRouteTests`, and check that every seed, every egg and all loose earth can be reached. When you change a level a lot, its way there has to change too.

The words on the screen while playing and their colors are in [`look.json`](../src/data/look.json). So are the pictures behind the level: `background` has one entry for each layer, from the farthest to the nearest. `speed` says how fast a layer scrolls, where 1 is as fast as the level and 0 stands still.

The game is drawn as [pixel art](../../../docs/man/AI-Guide.md#pixel-art). `view` in `look.json` is what the game wishes to show, 20 by 11.25 tiles. Each pixel of the pictures becomes 1, 2, 3 or more pixels of the window, so a window of another size or shape shows more of the level, or a little less.

Two commands find mistakes. The first one checks the values in all files, and the second one also reads the levels as the game does, and names the line and the column of each mistake:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Spadework
```

```sh
dotnet run --project tools/Shvlchck.Cli -- run games/Spadework --steps 1
```

A run without a window starts at the title screen too. These three lines of an input file go from there into the first level:

```text
hold menu-select for 1 step
wait 1 step
hold menu-select for 1 step
```
