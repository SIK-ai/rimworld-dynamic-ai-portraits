
## 2026-06-22 - Fix collection instantiation fallbacks
**Observation:** ModSettings collections were initializing their null fallbacks unconditionally, outside of `LoadSaveMode.PostLoadInit`.
**Action:** Moved the dictionary fallback instantiations into the `PostLoadInit` phase.
**Learning:** In RimWorld modding, `ModSettings` classes do execute `ExposeData()` during `LoadSaveMode.PostLoadInit`. Thus collection instantiation fallbacks and missing dictionary initializations should be strictly placed inside `if (Scribe.mode == LoadSaveMode.PostLoadInit)` to ensure they populate correctly after loading is fully completed.
