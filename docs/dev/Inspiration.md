❰ [Back to repository main page](../../README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-614x154.jpeg" alt="SHVLCHCK">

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

The game loop also uses a well-known technique: saving up real time, spending it in equal steps and blending what is left over. Glenn Fiedler's article [Fix Your Timestep!](https://gafferongames.com/post/fix_your_timestep/) describes it. Ours counts time in whole clock ticks, so rounding errors never build up.

No source code from any project was read for the game class or the loop. For the drawing ideas above, parts of the source of all four projects were read, and the code was then written from our own design.

***

❰ [Back to repository main page](../../README.md)
