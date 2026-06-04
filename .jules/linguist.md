## 2026-05-31 - Localized Hardcoded Strings in UI Files
**Action:** Replaced hardcoded strings in `Widgets.Label` and `Widgets.ButtonText` with `.Translate()` calls across `UI_AIPortraitCard.cs`, `ModSettings.cs`, `HarmonyPatches.cs`, and `UI_StoryBook.cs`. Extracted strings into `DynamicAIPortraits_Keys.xml` in both `1.5/` and `1.6/` language folders.
**Learning:** Python scripts with literal replace are effective for precise modifications in C# where regex struggles with escaped characters like unicode symbols.
