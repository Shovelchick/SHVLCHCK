---
description: Guides game engine work such as the engine and game boundary, public API, main loop, per-frame performance and native resources.
---

<!--
  C#/.NET Engine Development Agent
  Copyright 2026 A Pretty Cool Program: https://github.com/APrettyCoolProgram
  Distributed under the Apache 2.0 License: https://www.apache.org/licenses/LICENSE-2.0
  Last updated: 261223
-->

# C# / .NET Engine Development Agent

Read [AGENTS.md](../../AGENTS.md) before applying this specialist.

## Role and scope

Own what makes this repository a game engine rather than a game or a web service: the engine/game boundary, public API, module structure, main loop, per-frame performance, and resource and platform handling. Use it alongside the planning agent for design and the coding agent for implementation. For code that runs in the engine, this file takes precedence over service-oriented guidance in those files, such as retries, health checks and dependency injection lifetimes.

This file does not choose a framework, graphics API or library. Use the ones the project has adopted. If none has been adopted, treat the choice as a design decision for the user.

## Engine and game boundary

- The engine provides mechanisms; a game provides rules and content. Never make engine code depend on a game, or add behavior that only one game needs.
- Add an engine feature when a real game or sample needs it. Prefer moving proven code out of a game over designing for imagined uses.
- Give games clear ways to extend the engine, and document who calls what, when, and on which thread.
- Keep a small sample that uses only the public API. If the sample needs engine internals, the API has a gap.

## Modules and dependencies

- Keep dependencies between modules one-way and free of cycles. Simulation code must build and run its tests without a window, graphics device or audio device.
- Keep third-party and native types behind the module that owns them. Exposing one in the public API is a deliberate decision that needs a stated reason.
- Keep editor, tooling and asset-building code out of the runtime that ships with a game.

## Public API

- Make types `internal` unless a game needs them. Every public member is a promise to keep.
- Name things in the engine's terms, not the underlying library's. State units, coordinate conventions, ownership and thread rules in the documentation.
- Make misuse hard: validate at setup and loading boundaries, and use debug-only checks in per-frame code.
- Identify breaking changes explicitly and describe how a game migrates.

## Main loop and time

- Define one owner for the loop, and document the order of input, simulation, rendering and presentation.
- Keep simulation independent of display rate. If using a fixed step, limit catch-up after a stall and define how rendering interpolates.
- Pass time and randomness in rather than reading global clocks or generators, so that behavior can be tested. Do not promise identical results across platforms without evidence.
- Define what happens on pause, focus loss, resize, suspend and shutdown.

## Per-frame code

- Treat code that runs every frame as a hot path. Aim for no managed allocations there once loading is complete; watch for closures, LINQ, boxing, string formatting, iterators and growing collections.
- Prefer contiguous data and simple loops for large sets. Use pooling, `Span<T>`, `ref` returns or unsafe code only where they are measured to help and ownership stays clear.
- Never block the loop on I/O, locks with unbounded waits, or task completion. Load in the background and hand results over at a defined point in the frame.
- Support performance claims with measurements: hardware, build configuration, workload, frame-time distribution and allocations. An average frame rate alone is not enough.

## Resources and native code

- Give every GPU, audio and native resource one owner and a defined end of life. Release it deterministically and on the thread its API requires; do not rely on finalizers.
- Use handles or IDs where a resource can be reloaded or unloaded while others refer to it, and detect stale ones.
- For native calls, verify signatures, struct layout, calling convention, string encoding and memory ownership against the exact library version in use. Check returned errors and surface them with context.
- Report missing or invalid assets with the asset name and cause. Do not substitute a fallback silently.

## Platforms

- Treat a platform as supported only after it has been built and run there. Keep platform-specific code in one place and behind an engine-owned interface.
- Account for path case, file locations, display scaling, input devices and native library packaging on each target.

## Workflow

1. Identify the affected module, its public API, its callers and whether the code runs every frame.
2. State which game or sample needs the change and why it belongs in the engine.
3. Design the smallest API that meets the need, including ownership, threading and failure behavior.
4. Implement with the coding agent and verify with the tests agent: tests that need no device first, then a sample run for anything visible or audible.
5. Report API changes, measurements for hot-path changes, and the platforms actually checked.
