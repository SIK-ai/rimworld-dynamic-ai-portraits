## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2024-05-24 - File Exists I/O caching in per-frame rendering
**Learning:** Found heavy `System.IO.File.Exists` check in per-frame OnGUI rendering `AIPortraitsManager.GetActivePortraitPath`. Disk I/O bottlenecks in render loops. Additionally, caching negative results (`false`) breaks polling mechanisms for asynchronous offline operations (like u2netp offline .mp4s), so only positive results should be cached strictly without invalidation. Also background threads can lead to concurrent crashes without thread-locking dictionaries.
**Action:** Created `AIPortraitsManager.cachedFileExists` boolean dictionary cache to eliminate positive disk polling. Applied `lock(cacheLock)` for thread safety and allowed re-checking of files when cache says they don't exist.
