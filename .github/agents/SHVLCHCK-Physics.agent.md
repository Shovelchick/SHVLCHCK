---
description: Guides changes to the physics library, such as how balls move, its public API, accuracy, speed and identical results.
---

<!--
  SHVLCHCK Physics Agent
  Copyright 2026 A Pretty Cool Program: https://github.com/APrettyCoolProgram
  Distributed under the Apache 2.0 License: https://www.apache.org/licenses/LICENSE-2.0
  Last updated: 261224
-->

# SHVLCHCK Physics Agent

Read [AGENTS.md](../../AGENTS.md) before applying this specialist.

## Role and scope

Own `src/Shvlchck.Physics` and `tests/Shvlchck.Physics.Tests`. Use this file with the [Development agent](SHVLCHCK-Development.agent.md), which has the rules for all of the engine. A game that only uses the physics needs [the guide](../../docs/man/AI-Guide.md#physics) and not this file.

The marble game proved this library, and [What step 13 settled](../../docs/dev/Engine-Design.md#what-step-13-settled) and [What step 14 settled](../../docs/dev/Engine-Design.md#what-step-14-settled) have the reasons behind its design. Read both before changing how something moves.

## Boundaries

- The library depends on `Shvlchck.Core` and on nothing else. It never draws, plays a sound, reads a file, asks for the time or knows a game.
- No other engine library depends on it. A game names it in its own project, so that other games do not carry it.
- It knows balls, surfaces made of triangles, surfaces that a game moves, and areas. Add another shape or ability only when a game needs it, and ask the user first, because each one touches everything else.
- Turning game data into surfaces stays in the game.

## Public API

- Public are only the types that the guide's table lists. Everything else is `internal`, and the tests can see it.
- Name things for someone who knows only the guide: say what a value does to a ball, and never use a term of the calculation, such as "impulse" or "restitution".
- Use the same word for the same thing everywhere. `Position` is a place now, `PreviousPosition` the one before the last step, and `NextPosition` the one after the next. `PlaceAt` puts something somewhere without a movement.
- Positions and speeds are in units and seconds, and Y points up. The public API has `float` values, and the calculation has `double`.
- Refuse wrong values where they come in, with a message that says what to do. A value that is not a number must never reach the calculation.

## Rules for the calculation

Keep these true. Each one has tests.

- **A ball never gets inside a surface and never passes through it,** at any speed that `Ball` allows.
- **A ball never feels a seam** between two triangles that share an edge and lie flat, also between the ground and a platform that is level with it.
- **Nothing gains energy by itself.** After each small move, a ball or a group of balls has at most the energy from before, plus what gravity, a push, a platform or a bumper gave.
- **A platform never crushes a ball.** It waits, and says so in `MovedShare`.
- **The same steps give the same result, digit for digit.** Never depend on the order of a hash table, on threads, on time or on random numbers.
- **Windows and Mac should agree.** Use `PreciseVector` and `PreciseRotation`, and from `Math` only what is rounded exactly, such as the square root. Never use sine, cosine, `float.Lerp`, `Vector3.Transform`, `Vector3.Reflect`, `Vector3.Lerp`, fused operations or code for one kind of processor. A test looks for the most likely ones in the source. Do not promise equal results until someone has compared them on a real Mac.
- **A step makes no garbage.** Reuse lists and arrays.

## Changing how balls move

- Treat it as a change of every game that uses the library, even when it is an improvement. Say so to the user before making it.
- Fix a mistake by first writing a test that shows it.
- Never loosen a limit in a test to make it pass. Find out why the number changed.
- A change that should not alter any movement, such as a new name or a faster way, must leave the recorded runs of the marble game the same in every digit. [Change the physics](../../docs/dev/DEVELOPMENT.md#change-the-physics) says how to compare them.
- When a movement changes on purpose, the recordings and the automatic player of the marble game must still end well, and the user has to play it. No test can tell how rolling feels.

## Workflow

1. Name the game that needs the change, and check that the game cannot do it with what is there.
2. Keep a copy of `artifacts/recorded-runs` from before the change.
3. Write the tests first, with the smallest world that shows the behavior. `Lab` and `Ground` in the tests make one in a few lines.
4. Run the physics tests, then those of the marble game, then all.
5. Compare the recorded runs, and measure the time of a step in a release build when the calculation changed.
6. Bring the guide with its tested examples, the manual and [the known issues](../../docs/KNOWN-ISSUES.md#physics) up to date. Record ideas from other projects in `docs/dev/Inspiration.md`.
7. Report what changed for games, the measurements, and what only the user can judge.
