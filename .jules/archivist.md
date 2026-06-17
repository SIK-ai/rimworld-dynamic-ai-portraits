## 2024-05-18 - Prevent dailyLogBuffer loss on load
**Vulnerability:** The `dailyLogBuffer` and `rimLogLastLineRead` in `StoryLogTracker` were not being serialized, leading to loss of accumulated story logs during save/load cycles. Additionally, null checks for collections in `AIPortraitsSettings.ExposeData` were executed unconditionally instead of being properly scoped inside the `LoadSaveMode.PostLoadInit` phase, which could lead to unwanted overwrite and potential reference corruption.
**Action:** Added `StoryLogTracker.ExposeData()` explicitly called from `StoryOrchestrator.ExposeData()`. Moved the null collection checks in `AIPortraitsSettings.ExposeData` inside the `PostLoadInit` check block.
**Learning:** For `StringBuilder`, since the Verse save system doesn't natively serialize it, we must extract it to a `string` via `.ToString()`, serialize the string with `Scribe_Values.Look`, and then recreate the `StringBuilder` from the string inside the `LoadSaveMode.PostLoadInit` phase.

## 2024-05-18 - Correction on LoadSaveMode for value types
**Observation:** ModSettings bypass the standard component pass and are loaded manually, running exactly once during `LoadingVars` (and never hitting `PostLoadInit`).
**Action:** Reverted the collection null checks in `AIPortraitsSettings.ExposeData` back to the `LoadingVars` phase to prevent them from becoming unreachable dead code.
**Learning:** Scribe operations for local value-type representations (like extracting a `string` from `StringBuilder` for loading) can be immediately applied back to their complex objects during the `LoadingVars` pass. Deferring to `PostLoadInit` for simple local string loading will cause data loss if the local variable goes out of scope before the init phase occurs.
