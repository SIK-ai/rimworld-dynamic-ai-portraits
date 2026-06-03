## 2026-06-03 - Localize HarmonyPatches and ModSettings UI strings
**Action:** Replaced hardcoded English strings in `HarmonyPatches.cs` (`Widgets.Label`) with cached `.Translate()` calls to avoid hot-loop allocations. Replaced strings in `ModSettings.cs` with `.Translate()`. Created `Languages/English/Keyed/AIPortrait_Keys.xml` for translations.
**Learning:** Successfully cached Harmony patch UI strings instead of invoking `.Translate()` inside hot-loop GUI renders. Ensure HTML/XML special characters (like \u21bb) are escaped correctly.
