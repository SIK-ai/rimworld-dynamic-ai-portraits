## 2026-06-07 - Safe dictionary instantiation
**Action:** Moved fallback dictionary instantiations (e.g., `if (dict == null) dict = new Dictionary<K, V>();`) into the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block in `ModSettings.cs`.
**Learning:** In RimWorld modding, `Scribe_Collections.Look` sets a collection reference to `null` if the corresponding XML node is missing during loading. Therefore, fallback instantiations must be placed inside the `PostLoadInit` block to guarantee safe fallback instantiation without overriding actively populated collections during `Saving` mode.
