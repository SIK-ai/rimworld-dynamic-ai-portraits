## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## 2026-06-01 - Struct dictionary keys extended to all caches
**Learning:** Extending lightweight structs implementing `IEquatable<T>` (like `PawnFramingKey` with an `isLocked` flag) as Dictionary keys to completely eliminate all string allocations in per-frame rendering hotpaths (`GetStatus`, `GetPortraitTexture`) is straightforward but requires precise refactoring of all `TryGetValue`, `Remove`, and assignments.
**Action:** Always verify custom structs cover all variations of the previous string keys (e.g. `LockedSuffix`) and update the `Equals` and `GetHashCode` appropriately when refactoring away from string cache keys.
