## 2024-05-19 - Replace string allocation in GetCachedPawnState
**Observation:** `AIPortraitsManager.GetCachedPawnState()` was allocating a new string `cacheKey` via concatenation (`pawn.ThingID + "_" + framing`) every single frame during the `OnGUI` overlay rendering.
**Action:** Changed the type of `stateCache` from `Dictionary<string, CachedState>` to `Dictionary<PawnFramingKey, CachedState>`, utilizing the existing `PawnFramingKey` struct to eliminate the string allocation in the hot path.
## 2024-05-19 - Verify PawnFramingKey Struct Requirements
**Observation:** To use a custom struct like `PawnFramingKey` as a `Dictionary` key without introducing boxing allocations on lookups (from `ValueType.GetHashCode` and `ValueType.Equals`), the struct must implement `IEquatable<T>` and override `GetHashCode()` and `Equals()`.
**Action:** Verified that `PawnFramingKey` already correctly implements `IEquatable<PawnFramingKey>` and provides custom overrides for `Equals` and `GetHashCode`, meaning the replacement of `string` with `PawnFramingKey` is safe and effectively reduces GC allocations without introducing new boxing overhead.
