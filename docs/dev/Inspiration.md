❰ [Back to repository main page](../../README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-614x154.jpeg" alt="SHVLCHCK">

  <h1>Inspiration</h1>

</div>

Ideas we took from other projects. We take ideas and write our own code, as `AGENTS.md` explains.

| Project | License | Idea | Where we use it | How ours differs |
|---|---|---|---|---|
| [FNA](https://github.com/FNA-XNA/FNA), which follows Microsoft's XNA | Ms-PL, parts MIT | A game is a class with an `Update` method and a `Draw` method that the engine calls | `Game` and `GameRunner` in `src/Shvlchck.Engine` | The game class holds only the rules. Settings, the window and the loop live elsewhere. `Update` gets a numbered step instead of a clock, and `Draw` gets a frame that says how far to blend between steps |

The game loop also uses a well-known technique: saving up real time, spending it in equal steps and blending what is left over. Glenn Fiedler's article [Fix Your Timestep!](https://gafferongames.com/post/fix_your_timestep/) describes it. Ours counts time in whole clock ticks, so rounding errors never build up.

No source code from any project was read for this.

***

❰ [Back to repository main page](../../README.md)
