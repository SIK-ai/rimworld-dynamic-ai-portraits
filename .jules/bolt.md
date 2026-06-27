## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## 2024-05-19 - Cache Pawn.ThingID to prevent string allocations
**Learning:** Reading the `Pawn.ThingID` property creates a new string allocation on every access (`def.defName + thingIDNumber.ToString()`). Using this inside per-frame UI loops (like `GetActiveFraming`) causes massive Garbage Collection (GC) pressure.
**Action:** Created `GetCachedThingID(Pawn pawn)` that uses a Dictionary keyed by `pawn.thingIDNumber` to cache and return the string, completely eliminating allocations.
