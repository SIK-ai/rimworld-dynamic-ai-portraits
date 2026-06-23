## 2024-05-01 - ModSettings Scribe Initialization Fix
**Observation:** In `ModSettings.ExposeData`, `Dictionary` collections were being initialized using `if (collection == null) new Dictionary();` outside of `if (Scribe.mode == LoadSaveMode.PostLoadInit)`.
**Action:** Moved collection instantiation fallbacks inside the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block to ensure they safely initialize missing data only after all load phases are finalized.
**Learning:** Contrary to common misconceptions, `ModSettings` classes do execute `ExposeData()` during `LoadSaveMode.PostLoadInit`. Collection fallbacks should be placed in this block.
