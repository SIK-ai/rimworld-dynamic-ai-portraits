## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2024-06-22 - Use struct as dictionary key to prevent allocations in loops
**Learning:** In C#, using string concatenations (`"_" + string`) as keys in dictionaries that are queried frequently (e.g., inside `OnGUI` or update loops) creates constant garbage generation. Using a custom struct containing the required identifiers and implementing `IEquatable<T>` with overridden `GetHashCode` and `Equals` eliminates the allocation entirely.
**Action:** Replace string concatenation cache keys with custom structs that implement `IEquatable<T>` for any dictionary lookup running in hot loops.
