---
name: dod-review
description: Structured checklist for reviewing data layout decisions. Use when designing a new struct, array, or system to verify it follows the project's data-oriented conventions.
---

When the user asks you to review a data layout decision (or you're about to introduce a new data type), walk through this checklist. For each item, state whether it applies and explain the tradeoff.

## Checklist

1. **Struct vs class?** Does this need identity, polymorphism, or heap-shared mutation? If not, it should be a struct. If it's a struct, can it be `readonly`?

2. **Field sizes.** Can fields be `byte` instead of `int`? Default-constructed instances must be valid (enum value 0 = neutral state).

3. **Flat array storage.** If this data is keyed by grid position, is it stored in a flat 1D array indexed `y * Width + x`? No `[,]` 2D arrays.

4. **Array vs Dictionary.** If keyed by a bounded integer (tile index, unit index), use a parallel array with a sentinel value (`-1` for unset), not a `Dictionary` or `HashSet`.

5. **Hot/cold split.** Is mutable per-frame state separated from static definition data? Dynamic state (occupancy, cost, health) belongs in parallel arrays, not as fields on readonly definition structs like `Tile` or `UnitArchetype`.

6. **Scratch buffers.** If this method will be called frequently (pathfinding, AI eval), does it reuse a pre-allocated buffer instead of allocating? `Array.Clear` / `Array.Fill` on entry.

7. **Frontier data.** Do queues and working sets hold flat `int` indices, not `(int, int)` tuples?

8. **Ownership.** Who owns this data? GridMap owns spatial data (tiles, occupancy). GameState owns unit data. Actions own nothing — they read/write through State.

## How to present

For each item, one line:
- **Pass** — why it's fine
- **Flag** — what should change and why (cache implications, allocation cost, or clarity)
- **N/A** — doesn't apply to this case

End with a summary: what to change before implementing, and what's fine as-is.
