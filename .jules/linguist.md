## 2024-05-24 - Extracting strings in HarmonyPatches.cs
**Observation:** Found several hardcoded English strings in UI rendering hot loops in HarmonyPatches.cs.
**Action:** Extracted strings to Languages/English/Keyed/Keys.xml and replaced them with cached .Translate() calls to avoid GC alloc and overhead in the ExtraOnGUI hot path.
**Learning:** Always use lazy evaluation for caching translations in hot loops when static initialization order is unsafe.
