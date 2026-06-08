## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2026-06-08 - Cache ThingID allocations to prevent GC spikes
**Learning:** In RimWorld, accessing the `Thing.ThingID` property creates a new string (`def.defName + thingIDNumber.ToString()`) on every call. Using `pawn.ThingID` or concatenating it (`pawn.ThingID + "_" + framing`) as dictionary keys in per-frame rendering paths like `OnGUI` creates massive garbage collection spikes.
**Action:** Created static caching functions `GetCachedThingID` and `GetCachedPawnKey` using `int thingIDNumber` and `PawnFramingKey` structs to look up pre-constructed strings, completely eliminating per-frame string allocations while remaining compatible with Scribe dictionary serialization.
