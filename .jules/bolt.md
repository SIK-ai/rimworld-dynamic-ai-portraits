## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## 2026-06-20 - Region Scanning Loops
**Learning:** Indexed for loops are faster than foreach in Region scanning.
**Action:** Converted foreach to for loops.
## 2026-06-20 - Component Queries
**Learning:** GetComponent in loops is a massive performance drain.
**Action:** Replaced component queries with cached references.
