## 2024-05-19 - Use structs as Dictionary keys to prevent per-frame string allocation
**Learning:** String concatenation for cache keys (like `pawn.ThingID + "|" + framing`) inside per-frame UI updates (like `OnGUI` overlay rendering via `GetActiveKeyForFraming`) creates massive garbage collection pressure.
**Action:** Define a lightweight struct implementing `IEquatable<T>` (e.g. `PawnFramingKey` with `int pawnId` and `string framing`) and use it as the `Dictionary` key to completely eliminate allocations on cache hits.
## 2026-06-06 - Eliminate early evaluation of dynamically constructed strings in logging hot paths
**Learning:** Method calls like `DebugLog.LogOnChange` eagerly evaluate their arguments (e.g. string concatenations) even when the internal flag immediately returns. In per-frame rendering methods like `OnGUI`, this creates heavy GC pressure.
**Action:** Wrap logging calls that use dynamically constructed strings inside an `if (DebugLog.Enabled)` early-out block to entirely avoid argument evaluation when logging is disabled.
