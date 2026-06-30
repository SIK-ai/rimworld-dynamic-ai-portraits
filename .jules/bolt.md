## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## YYYY-MM-DD - File.Exists in Hot Path Cache Check
**Learning:** `AIPortraitsManager.GetActivePortraitPath` was doing a synchronous `File.Exists` check on the returned path from the configuration dictionary. This method is called repeatedly on the render thread (e.g. via `GetPortraitTexture`), leading to massive unnecessary disk I/O and entirely defeating the purpose of the in-memory fast path and `knownMissingFiles` caching mechanism further down the chain.
**Action:** Always be mindful of calling synchronous disk operations inside getter methods or cache lookups, especially if those methods will be invoked per-frame or per-tick.
