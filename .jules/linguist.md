## Localization update
**Observation:** Hardcoded English strings used in ModSettings.cs, HarmonyPatches.cs, UI_AIPortraitCard.cs
**Action:** Replaced hardcoded strings with `.Translate()` and extracted strings to Languages/English/Keyed/AIPortraits.xml
**Learning:** Found string usages across multiple classes for the portrait UI. Translated "Making alive...", "Painting...", "Click ↻ to animate", "No portrait\\nClick ↻ to generate", "✖ {0}" (Error/Veo Error).
