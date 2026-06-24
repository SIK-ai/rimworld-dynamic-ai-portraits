## 2024-05-18 - Fix missing dictionary initializations in ModSettings

**Issue:** Dictionary initializations were not guarded by `LoadSaveMode.PostLoadInit` during `ModSettings.ExposeData()`.
**Resolution:** Wrapped collection instantiation fallbacks inside `if (Scribe.mode == LoadSaveMode.PostLoadInit)` to ensure they correctly run after loading completes.
