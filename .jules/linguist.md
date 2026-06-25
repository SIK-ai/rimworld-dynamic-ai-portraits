## 2025-03-05 - HarmonyPatches UI Localization
**Observation:** `Source/HarmonyPatches.cs` contained multiple hardcoded strings inside `Widgets.Label` and `TooltipHandler.TipRegion` (e.g., "Making alive...", "Click ↻ to animate", "Toggle Video Mode OFF...").
**Action:** Created `Languages/English/Keyed/DynamicAIPortraits_Keys.xml` and moved 11 strings into `<LanguageData>`. Replaced hardcoded occurrences in C# with `DynamicAIPortraits_...Translate()`.
**Verification:** Validated XML syntax via `xmllint` and C# syntax via `mcs --parse`.
