## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2024-05-20 - GameComponent ticking performance
**Learning:** `GameComponent` lacks native `TickRare()` or `TickLong()` overrides, causing `GameComponentTick()` to fire every tick. Unoptimized implementations often evaluate conditions or access settings needlessly on non-target ticks.
**Action:** To optimize `GameComponentTick()`, manually stagger execution and hoist the modular check into an early exit guard clause (e.g., `if (Find.TickManager.TicksGame % 2000 != 0) return;`) to prevent evaluating subsequent conditions on non-target ticks.
