---
description: Guides data kept outside the engine, such as JSON files, game data folders, format versions, validation and player settings.
---

<!--
  SHVLCHCK Game Data Agent
  Copyright 2026 A Pretty Cool Program: https://github.com/APrettyCoolProgram
  Distributed under the Apache 2.0 License: https://www.apache.org/licenses/LICENSE-2.0
  Last updated: 261223
-->

# SHVLCHCK Game Data Agent

Read [AGENTS.md](../../AGENTS.md) before applying this specialist.

## Role and scope

Own what lives outside the engine and how it is laid out, described, checked and loaded. Use the [Export agent](SHVLCHCK-Export.agent.md) for how data is packed into a finished game, and the [AI First agent](SHVLCHCK-AIFirst.agent.md) for error messages and command output.

## What goes outside

- Keep content and tuning in data files: settings, levels, characters, items, dialogue, input bindings, art, sound and text shown to players. If someone might want to change a value without changing how the game works, it belongs in data.
- That includes sizes, positions, distances, speeds, timings, colors and counts, also for things that are only drawn. Leave a number in the code only when it is part of how the code works, such as a limit that keeps a loop from running forever, and say why next to it.
- Keep game logic in C#. Do not add conditions, expressions or scripting to JSON. If data starts to need them, stop and raise it as a design decision.
- Engine code never contains a game's content, names or file paths. The engine defines how to load and check data; each game supplies the data and its types.

## Files and folders

- Keep each game's data in one root folder, `games/<Name>/src/data/`, grouped by kind, such as `levels/`, `items/` and `art/`. Do not mix it with the C# files or build output next to it.
- Use lowercase names with hyphens and forward slashes, and match case exactly. A path that works on Windows can fail on a system that is strict about case.
- Prefer several small files with one subject each over one large file.
- Refer to things by a stable text ID, not by position or display name. Refer to files by path relative to the data root.

## JSON rules

- Use strict JSON in UTF-8 with camelCase property names. Include the unit in the name when it is not obvious, such as `speedPixelsPerSecond`.
- Give every kind of file a format version and a JSON Schema. The schema is the format's reference: describe each property, its unit, its limits and whether it is required. Do not maintain a second full description in prose.
- Change the schema, the C# type, the existing data files and the tests together.
- Raise the format version when existing files would no longer load or would mean something different, and say how to update them.

## Loading and checking

- Treat an unknown, missing, duplicate or out-of-range property as an error. Do not guess, skip it or substitute a default silently. An optional property states its default in the schema.
- Report the file, line, property, what was found and what was expected. Report every problem that can be found in one pass, not only the first.
- Check references between files, such as an item ID or an image path, as well as each file on its own.
- Provide a command that checks all of a game's data without opening a window, and use the same loading code as the game so that the two cannot disagree.
- Use `System.Text.Json` source generation instead of reflection, because exported games are compiled ahead of time.
- Load through one engine-owned interface that hides whether data comes from a loose folder or a pack. Loose folders are for development; exported games read the pack in place.
- Treat all data files as untrusted input: limit sizes and nesting, and reject paths that leave the data root.

## Player files

- Keep saves and player settings in the user's own application data folder, never beside the game or in its data. Get the location from the platform layer.
- Give saves and settings a format version too. Write to a temporary file and then replace the original, so that a crash cannot destroy a save.
- An older save is migrated or refused with a clear message. Never overwrite one that could not be read.

## Workflow

1. Decide whether the information is content, logic or a player file.
2. Write the schema and one small valid example before the loading code.
3. Implement loading and checking, then test valid, invalid and older files.
4. Run the data check on every game that uses the format, and report the result.
