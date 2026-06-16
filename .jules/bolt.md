## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2026-06-16 - [Tick optimization for GameComponent]
**Learning:** RimWorld's `GameComponent` class only provides a `GameComponentTick()` method, which executes every single tick. It lacks native `TickRare()` (250 ticks) or `TickLong()` (2000 ticks) variants. Unconditional logic or continuous polling inside this method can cause severe CPU bottlenecks over time, especially in late-game colonies.
**Action:** When creating a `GameComponent` that only needs periodic execution, always inject an early-return modulo check (e.g., `if (Find.TickManager.TicksGame % 2000 != 0) return;`) at the very beginning of the `GameComponentTick()` method to bypass the logic entirely and conserve CPU cycles on off-ticks.
