## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## 2026-06-05 - Wrap Debug Logs in Hot Paths
**Learning:** Method arguments like string concatenations or memory-allocating properties (like `pawn.ThingID`) are evaluated before the method call, even if the method returns early. In hot paths like `OnGUI`, this causes massive GC pressure.
**Action:** Always wrap debug log methods with an early-out check (e.g. `if (DebugLog.Enabled)`) in hot paths to prevent argument evaluation when logging is disabled.
