## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2026-06-11 - Unity Properties and Disk I/O in Per-Frame Updates
**Learning:** Unity properties like Application.persistentDataPath marshal strings from C++ to C#, causing memory allocations. Calling them alongside Directory.Exists inside per-frame UI loops (like OnGUI) creates severe GC pressure and blocks the main thread with disk I/O.
**Action:** Always lazily evaluate and cache static directory paths and Unity engine properties using a backing field rather than recomputing them on every access.
