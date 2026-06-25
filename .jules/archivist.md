## 2024-05-24 - Fix collection instantiation in ExposeData
**Issue:** Dictionary instantiations in ModSettings.ExposeData() were executing unconditionally instead of within LoadSaveMode.PostLoadInit.
**Fix:** Moved collection fallback initializations inside if (Scribe.mode == LoadSaveMode.PostLoadInit) to ensure they safely initialize after RimWorld's loading pipeline finalizes.
