## 2024-05-18 - [Save system fix] Move collection null-checks to PostLoadInit
**Issue:** Collection dictionaries were being null-checked outside `Scribe.mode == LoadSaveMode.PostLoadInit` in `AIPortraitsSettings.ExposeData()`.
**Action:** Moved the null instantiations inside the `PostLoadInit` block to ensure they correctly fall back to default values after loading is complete, per Archivist boundaries.
