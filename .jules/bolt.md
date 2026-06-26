## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## 2024-05-20 - Eliminate ThingID property allocations
**Learning:** In RimWorld, reading the `Pawn.ThingID` property creates a new string allocation every single time (`def.defName + thingIDNumber`), causing massive GC pressure when used in per-frame cache lookups.
**Action:** Cache the `Pawn.ThingID` string in a `Dictionary<int, string>` keyed by the pawn's `thingIDNumber` to avoid string allocation on property access.
