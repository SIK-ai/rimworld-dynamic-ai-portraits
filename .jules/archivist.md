## 2026-06-11 - Moved collection null checks to PostLoadInit
**Action:** Moved Dictionary null initializations in `AIPortraitsSettings.ExposeData()` into the `Scribe.mode == LoadSaveMode.PostLoadInit` block.
**Learning:** Checking for null collections should be done during `PostLoadInit` to ensure they are properly initialized if missing from save data, adhering to Archivist bounds.
