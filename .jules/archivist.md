## 2026-06-10 - Wrap dictionary fallbacks in PostLoadInit
**Action:** Moved the null-check instantiations for dictionaries in `ModSettings.cs`'s `ExposeData()` into an `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block.
**Learning:** `Scribe_Collections.Look` sets collections to null during loading if the node is missing, but initializing them globally outside `PostLoadInit` can overwrite data during `Saving` mode.
