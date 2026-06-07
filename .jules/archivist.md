## 2026-06-07 - Safe Collection Initialization in ExposeData
**Action:** Moved fallback instantiation of collections (e.g., `if (activePortraits == null) activePortraits = new Dictionary<string, string>();`) inside the `Scribe.mode == LoadSaveMode.PostLoadInit` block in `Source/ModSettings.cs`.
**Learning:** In RimWorld, `Scribe_Collections.Look` sets a collection to null if its node is missing. Initializing them unconditionally outside of `PostLoadInit` can overwrite actively populated collections during `Saving` mode, leading to data loss.
