---
description: Guides what an AI model needs to build games with the engine, such as documentation, examples, error messages and self-checks.
---

<!--
  SHVLCHCK AI First Agent
  Copyright 2026 A Pretty Cool Program: https://github.com/APrettyCoolProgram
  Distributed under the Apache 2.0 License: https://www.apache.org/licenses/LICENSE-2.0
  Last updated: 261223
-->

# SHVLCHCK AI First Agent

Read [AGENTS.md](../../AGENTS.md) before applying this specialist.

## Role and scope

Own what lets an AI model build a game with this engine and check its own work. Assume the reader is a model that has never seen the engine and has only the repository to learn from. What helps the model should help a person too.

Use the [XML documentation agent](Dotnet-CSharp-XmlDocumentation.agent.md) and the [technical documentation agent](Dotnet-CSharp-TechnicalDocumentationAndManuals.agent.md) for how documentation is written. This file covers what must exist and how it is kept true.

## Easy to predict

- Provide one obvious way to do each common task. Before adding a second way, improve or replace the first.
- Use the same names, argument order, units and patterns across modules. Prefer full words to abbreviations.
- Let the compiler catch mistakes where it can: distinct types for easily confused values, required members and no hidden setup order.
- Avoid behavior that cannot be seen from the code, such as discovery by naming convention or global state.

## Documentation

- Keep one short starting page that says what the engine does, how to create, run, check and export a game, and where to find the rest.
- Give each module a page with its purpose, a small complete example, its limits and common mistakes. Keep it short enough to read whole.
- Update documentation in the same change as the code. Wrong documentation is worse than none, because a model will trust it.
- State plainly what does not exist yet, so that a model does not invent it.

## Examples

- Keep examples small, complete and focused on one task, using only the public API.
- Build and run examples as part of the tests. Do not keep example code in documentation that nothing compiles.
- Show the recommended way only.

## Error messages

- Say what went wrong, where, what was expected and what to do next. Include the actual value, and the file and line for data.
- Fail at the first point where the mistake can be known, not later as a strange result on screen.
- Give errors a game author can cause a stable code that can be searched for in the documentation.
- Never hide a failure to keep a game running.

## Self-checks

A model cannot watch the screen, so every game must be checkable from the command line. Provide these as the engine grows, and extend them rather than writing one-off versions in a game:

- Run without a window for a set number of steps.
- Play back recorded or scripted input with a fixed time step and random seed, and get the same result on the same build and machine.
- Save a screenshot at a chosen step.
- Write out game state as text, such as positions, score and current screen.
- Check all data files.

Commands finish on their own, return a nonzero exit code on failure, and print short results that a program can read. They never wait for a key press or show a dialog.

A run without a window does not prove that drawing or sound works. Look at a screenshot for anything visible, and say when something still needs a person to see, hear or play it.

## Workflow

1. For each new feature, ask what a model with only the repository would need to use it and to know that it worked.
2. Add the documentation, example, errors and check in the same change as the feature.
3. Follow the documentation literally to do one task. Fix whatever was missing or wrong.
4. When a model misuses the engine, fix the API, error or documentation first, and add a warning only if that is not enough.
