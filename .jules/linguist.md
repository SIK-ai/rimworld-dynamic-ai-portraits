## 2026-06-13 - Extract Hardcoded English Strings
**Observation:** Found hardcoded English strings in UI hot loops in HarmonyPatches.cs and UI_AIPortraitCard.cs
**Action:** Extracted strings to DynamicAIPortraits_Keys.xml and replaced usage with cached `.Translate()` strings to prevent per-frame GC allocation.
