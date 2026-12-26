---
description: Guides changes to the tile map library, such as its map format, how boxes move through tiles, its public API and identical results.
---

<!--
  SHVLCHCK Tile Maps Agent
  Copyright 2026 A Pretty Cool Program: https://github.com/APrettyCoolProgram
  Distributed under the Apache 2.0 License: https://www.apache.org/licenses/LICENSE-2.0
  Last updated: 261226
-->

# SHVLCHCK Tile Maps Agent

Read [AGENTS.md](../../AGENTS.md) before applying this specialist.

## Role and scope

Own `src/Shvlchck.TileMaps` and `tests/Shvlchck.TileMaps.Tests`. Use this file with the [Development agent](SHVLCHCK-Development.agent.md), which has the rules for all of the engine, and with the [Game Data agent](SHVLCHCK-GameData.agent.md) for the map format. A game that only uses maps needs [the guide](../../docs/man/AI-Guide.md#2d-levels) and not this file.

Spadework proved this library. [What step 25 settled](../../docs/dev/Engine-Design.md#what-step-25-settled), [What step 33 settled](../../docs/dev/Engine-Design.md#what-step-33-settled) and, for wide boxes and the view from above, [What step 35 settled](../../docs/dev/Engine-Design.md#what-step-35-settled) have the reasons behind its design. Read them before changing how something moves.

## Boundaries

- The library depends on `Shvlchck.Core` and on nothing else. It never draws, plays a sound or knows a game. Animations and the camera for levels are in other libraries, and neither side knows the other.
- No other engine library depends on it. A game names it in its own project, so that other games do not carry it.
- **It has no gravity, no speed and no time.** A game says how far a box goes. Jumping, walking and enemies belong in the game, and a game that is seen from above must work without any of them.
- What a tile means beyond its shape is a mark, which is only a name. Never give a mark a meaning here.
- A tile is one unit wide and high. Row 0 is the lowest one, and Y points up.

## Rules for moving a box

Keep these true. Each one has tests.

- **All places are whole numbers of subpixels,** 512 for one tile. A box moves by one subpixel at a time, so nothing is ever skipped at any speed. What is smaller than a subpixel is kept for the next move.
- **The same steps give the same result, digit for digit,** on every computer. Whole numbers do this by themselves. Never store a place as `float`.
- **A box is never inside solid ground** unless the game puts it or the ground there. Then it stays where it is, and `IsFree` says so.
- **A box never feels a join** between two tiles, such as from a slope to flat ground or between two halves of a gentle slope.
- **The middle of the lower side stands on a slope,** and the corner on the uphill side reaches into it. This is for a box that is at most one tile wide.
- **A box that is wider than one tile rests on the highest ground below it,** like a crate, and never reaches into a slope. A change to one of the two rules must not change the other. `WideBoxTests` and `FreeWalkTests` cover wide boxes.
- **A ledge holds only from above,** and only a box whose lower side is exactly at its top.
- **A moving ledge never pushes or crushes.** Where something is in the way, the box stays and the ledge goes on.
- **A move makes no garbage.** Go through lists by index.
- `GroundCheck` in `tests/Shared` compares each place with the shapes of the tiles in a second, simpler way. Use it for every new shape and movement.

## The map format

- A level is readable as a drawing. All mistakes of a map are listed at once, each with its line and column.
- Games have their own files around it. `TileMapEntry` is only a part, so a new value in it must be one that can be left out.
- A new shape needs a surface, a name that says what it looks like, its height in `GetGroundHeight`, and tests for its joins with every shape that can stand beside it.

## Changing how boxes move

- Treat it as a change of every game that uses the library, even when it is an improvement. Say so to the user before making it.
- Fix a mistake by first writing a test that shows it. `MapDrawing` in `tests/Shared` makes a map from a few lines of text.
- A change that should not alter any movement must leave `artifacts/recorded-runs/Spadework.txt` the same in every digit. [Change the tile maps and animations](../../docs/dev/DEVELOPMENT.md#change-the-tile-maps-and-animations) says how to compare it.
- When a movement changes on purpose, `LevelRouteTests` of Spadework must still reach every exit, seed and egg, and the user has to play it. No test can tell how a jump feels.

## Workflow

1. Name the game that needs the change, and check that the game cannot do it with what is there.
2. Keep a copy of `artifacts/recorded-runs` from before the change.
3. Write the tests first, with the smallest map that shows the behavior.
4. Run the tests of this library, then those of the games that use it, then all.
5. Bring the guide with its tested examples, the manual and [the known issues](../../docs/KNOWN-ISSUES.md#drawing) up to date. Record ideas from other projects in `docs/dev/Inspiration.md`.
6. Report what changed for games, and what only the user can judge.
