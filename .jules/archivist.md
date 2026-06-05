## 2026-06-05 - Safe Scribe Collection Fallbacks
**Action:** Moved Dictionary null-checks and fallback instantiations into the `Scribe.mode == LoadSaveMode.PostLoadInit` block in `ModSettings.cs`.
**Learning:** Scribe_Collections.Look sets collections to null when XML nodes are missing, and recreating them outside PostLoadInit can overwrite actively populated collections during the Saving phase.
