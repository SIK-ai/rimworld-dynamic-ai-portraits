
## 2026-06-03 - Struct Dictionary Key for stateCache
**Action:** Converted stateCache in UI_AIPortraitCard.cs from Dictionary<string, CachedState> to Dictionary<PawnFramingKey, CachedState> and replaced string cache keys (pawn.ThingID + "_" + framing) with new PawnFramingKey(pawn.thingIDNumber, framing).
**Learning:** Using struct Dictionary keys implementing IEquatable<T> instead of dynamic string concatenations eliminates string allocation and subsequent GC spikes in hot paths.
