## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.

## 2026-06-13 - Cache Application.persistentDataPath to reduce GC allocation and main thread blocking
**Learning:** Accessing properties like `Application.persistentDataPath` (which marshals strings from C++ to C#) or performing disk I/O (e.g., `Directory.Exists`) inside per-frame UI loops (like `OnGUI`) causes severe garbage collection pressure and blocks the main thread.
**Action:** Always lazily evaluate and cache static directory paths and Unity engine properties using a backing field.
