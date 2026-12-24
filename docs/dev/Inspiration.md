❰ [Back to repository main page](../../README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Inspiration</h1>

</div>

Ideas we took from other projects. We take ideas and write our own code, as `AGENTS.md` explains.

| Project | License | Idea | Where we use it | How ours differs |
|---|---|---|---|---|
| [FNA](https://github.com/FNA-XNA/FNA), which follows Microsoft's XNA | Ms-PL, parts MIT | A game is a class with an `Update` method and a `Draw` method that the engine calls | `Game` and `GameRunner` in `src/Shvlchck.Engine` | The game class holds only the rules. Settings, the window and the loop live elsewhere. `Update` gets a numbered step instead of a clock, and `Draw` gets a frame that says how far to blend between steps |
| [FNA](https://github.com/FNA-XNA/FNA), which follows Microsoft's XNA | Ms-PL, parts MIT | Sprites that follow each other and use the same texture share one draw command | `DrawPlan` in `src/Shvlchck.Graphics` | The game does not begin and end batches or choose a sorting mode. The engine sorts the whole picture, with sprites and models in one list |
| [MonoGame.Extended](https://github.com/MonoGame-Extended/Monogame-Extended) | MIT | The camera converts between places on the screen and in the world | `Camera` in `src/Shvlchck.Graphics` | One camera has a flat and a perspective view. The conversion takes a Z value and can answer that there is no such place |
| [Apos.Shapes](https://github.com/Apostolique/Apos.Shapes) | MIT | Each shape is a simple rectangle, the graphics card does the rest, and the shaders ship inside the library | `SpriteInstance` and `Shaders/` in `src/Shvlchck.Graphics` | The processor sends one small record for each sprite, and the graphics card makes its four corners. The shaders are plain HLSL, converted by our own command |
| [Stride](https://github.com/stride3d/stride) | MIT | One number holds everything that decides the drawing order, and drawing without a window uses the same code | `SortEntry` and `ImageRenderer` in `src/Shvlchck.Graphics` | The number holds only the layer, solid or see-through, and the distance. There is one fixed order instead of stages that a game sets up |
| Dungine, an older engine by A Pretty Cool Program | Apache 2.0 | Everything that defines a game is in one data folder, and data files name other files by their path from that folder | `GameData` and `DataValueAttribute` in `src/Shvlchck.Core` | Names are lowercase and must match exactly. Every value is described, checked and reported with its line. An exported game reads its pack in place and never unpacks it |
| [MLEM](https://github.com/Ellpeck/MLEM) | MIT | One thing a player can do has several keys and buttons, from any device | `InputFile` and `InputState` in `src/Shvlchck.Core` | Actions have names and live in a data file instead of in code. Each has a strength from 0 to 1, and the engine records actions instead of keys |
| [Duack](https://github.com/ultimateownsz/Duack) | MIT | Music and effects have separate volumes, only so many effects play at once, and a volume slider is squared so that it sounds even | `SoundMixer` in `src/Shvlchck.Audio`, and `SoundPlayer` in `games/Breakout` | Duack manages the sounds of another library. Ours mixes the samples itself, so it runs and is tested without a sound device |
| [FontStashSharp](https://github.com/FontStashSharp/FontStashSharp) | zlib | Each character has a place in a picture, an offset and a distance to the next one, and text can be measured without drawing it | `Font` and `Text` in `src/Shvlchck.Graphics` | Fonts are a picture and a checked JSON file instead of TTF files. A missing character is an error, and the same text can be drawn on the screen or in the world |
| [Box3D](https://github.com/erincatto/box3d) | MIT | Whether an edge between two triangles may push a ball follows from where the ball is compared with both of them | `NearPointFinder` in `games/MarbleRun/src/Physics` | Box3D corrects or skips contacts of any shape. Ours has only balls, so one exact rule is enough: a place pushes only if nothing beside it is nearer to the ball. Where a surface ends, it acts as if a wall hung down there |
| [Box3D](https://github.com/erincatto/box3d) | MIT | Slowing down by rolling is a value of its own that depends on how hard the ball is pressed down, and a bounce never adds energy | `ContactSolver` in `games/MarbleRun/src/Physics` | Ours turns the ball around the place where it touches the ground, so braking never makes it slide. It compares the whole energy after each move with the energy before, and slows the ball down if there is too much |
| [Box3D](https://github.com/erincatto/box3d) | MIT | Tests roll a ball over the seams of a flat floor and look for pushes in impossible directions | `SeamTests` in `tests/Shvlchck.MarbleRun.Tests` | Ours compare every step with the same run on one large triangle, and check each push with a slow, separate calculation |
| [Jolt Physics](https://github.com/jrouwe/JoltPhysics) | MIT | Which edges are real and which are only seams is worked out once, when a surface is made | `SurfaceBuilder` in `games/MarbleRun/src/Physics` | Jolt uses the answer to correct the direction of a push. Ours leaves seams out altogether. A bend counts as a seam only below 0.006 degrees, not below a few degrees |
| [Jolt Physics](https://github.com/jrouwe/JoltPhysics) and [Box3D](https://github.com/erincatto/box3d) | MIT | The same result on every computer, by using only calculations that are rounded the same way everywhere | `PreciseVector` and `PreciseRotation` in `games/MarbleRun/src/Physics` | Both set options of a C or C++ compiler. .NET has none, so ours has its own small types and avoids the methods of .NET that may differ. A test looks for them in the source |

The game loop also uses a well-known technique: saving up real time, spending it in equal steps and blending what is left over. Glenn Fiedler's article [Fix Your Timestep!](https://gafferongames.com/post/fix_your_timestep/) describes it. Ours counts time in whole clock ticks, so rounding errors never build up.

The random numbers use SplitMix64, a published method by Guy Steele, Doug Lea and Christine Flood, described in their paper *Fast Splittable Pseudorandom Number Generators*. The code is written from the description of the method, whose constants are part of it.

For the marble game's physics, the parts of Box3D and Jolt Physics about edges, contacts and equal results were read, and Box3D's tests for bumps on seams. The code was then written from our own design. ReactPhysics3D (zlib) was only looked at briefly, and of jitterphysics2 (MIT) only the list of its files, so nothing was taken from them. The course format and the camera follow no other project.

No source code from any project was read for the game class, the loop, the random numbers or anything else in step 7. For the data idea, only Dungine's documents and a few of its data files were read, not its code. For the drawing ideas above, parts of the source of all four projects were read, and the code was then written from our own design. For input, only MLEM's `Keybind` class was read. For sound and text, parts of the source of Duack and FontStashSharp were read. Breakout's sounds, tune and font were made for it by small scripts. Breakout is a well-known kind of game, and no other version's code or art was looked at.

***

❰ [Back to repository main page](../../README.md)
