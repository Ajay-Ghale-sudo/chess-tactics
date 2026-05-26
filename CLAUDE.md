# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Chessotron is an **s&box** game (Garry Newman's Source 2 platform). It is a chess-like grid game with elevation, custom unit classes, and movement rules that extend beyond standard chess.

This is a **practice project for learning data-oriented programming patterns**. When proposing changes — especially anything touching data layout, memory, or hot paths — explain the reasoning in detail (tradeoffs, cache implications, alternatives considered). Do not silently apply DOD patterns; teach them.

## Build / Run

- s&box games compile via the **s&box editor**, not `dotnet build`. Do not suggest `dotnet build` / `dotnet run` / `dotnet test` workflows.
- Engine references live under `D:/SteamLibrary/steamapps/common/sbox/`. The `.csproj` is auto-managed and gitignored.
- Target framework: `net10.0`, `LangVersion 14`. Use latest C# features freely.
- There is no test framework set up. Do not invent test commands.

## Style (overrides C# defaults)

- **Tabs**, size 4. CRLF line endings.
- **Allman braces** — opening brace on its own line, including for methods, classes, and control flow.
- **Expression-bodied accessors and properties preferred** (`=> ...`), but not for methods or constructors.
- **Nullable is disabled** (`<Nullable>disable</Nullable>`) — do not add `?` annotations or nullability operators.
- Pattern matching, `switch` expressions, and target-typed `new()` are preferred where they fit.

## Global usings (already wired in `Code/Assembly.cs`)

Do not add `using` statements for these — they are global:

- `Sandbox`
- `System.Collections.Generic`
- `System.Linq`

## Data-oriented conventions in this codebase

These are the patterns the user is learning and applying. Follow them, and when introducing new code, prefer them over textbook OOP:

- **Tile data is a `readonly struct`**, byte-sized fields where possible. Default-constructed tiles must be valid (enum value 0 = the neutral state).
- **Grid storage is a flat 1D array**, indexed `y * Width + x`. Do not introduce `[,]` 2D arrays.
- **Bounded-integer keys → arrays, not `Dictionary` / `HashSet`.** Anything keyed by `(x, y)` or a flat tile index should be a parallel array sized to the grid, with a sentinel (e.g., `-1`) for "unset."
- **Hot/cold split**: dynamic per-tile state (occupancy, cost, came-from) lives in *parallel arrays* outside `Tile`, not as mutable fields on `Tile`.
- **Reusable scratch buffers** for methods called frequently (pathfinding, flood fill, AI eval). Allocate once as private fields; `Array.Clear` / `Array.Fill` on entry.
- **Frontier queues hold flat `int` indices**, not `(int, int)` tuples.
- When proposing a `class` for data that could be a `struct`, justify it (identity, polymorphism, or heap-shared mutation).

## Project layout

- `Code/Core/` — gameplay data structures (Tile, GridMap, Unit, MoveResult)
- `Code/Assembly.cs` — global usings
- `Assets/`, `Editor/`, `Libraries/`, `Localization/`, `ProjectSettings/` — engine-managed, generally don't touch
