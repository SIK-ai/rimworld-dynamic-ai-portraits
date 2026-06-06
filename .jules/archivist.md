## 2026-06-06 - Safe Fallback Dictionary Instantiation
**Action:** Moved fallback dictionary instantiations (e.g., `activePortraits = new Dictionary<string, string>();`) into the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block in `ModSettings.cs`.
**Learning:** In RimWorld modding, `Scribe_Collections.Look` sets a collection reference to null if the XML node is missing during load. Fallback instantiations must be inside `PostLoadInit` to prevent them from wiping out actively populated collections during `Saving` mode if placed unconditionally in `ExposeData`.
