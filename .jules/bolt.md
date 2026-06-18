## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## 2024-06-18 - Use structs as Dictionary keys for internal caches
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "_" + framing`) inside per-frame UI updates creates massive garbage collection pressure.
**Action:** Changed internal dictionaries (loadedTextures, stateCache, requestStatus, etc) to use PawnFramingKey struct to completely eliminate allocations on cache hits.
