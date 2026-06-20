## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2024-06-20 - Tick loop modulo check optimization
**Learning:** Multiple custom modulo stagger checks (e.g., `% 2000` and `% 60000`) in hot paths like `Tick` are evaluated on every game tick, causing redundant calculations.
**Action:** Nest the check for the larger multiple inside the block of the smaller, common-factor multiple to prevent evaluating the larger modulo operation on every game tick.
