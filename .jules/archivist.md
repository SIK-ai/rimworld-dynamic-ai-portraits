## 2026-06-15 - Wrap collection initializations in PostLoadInit
**Action:** Wrapped the dictionary null initializations inside the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block in `ModSettings.ExposeData()`.
**Learning:** In RimWorld's Scribe save system, `Scribe_Collections.Look` can assign `null` to a collection if it is not present in the save file. To prevent null reference exceptions, always check for and re-initialize null collections explicitly inside the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block within `ExposeData()`.
