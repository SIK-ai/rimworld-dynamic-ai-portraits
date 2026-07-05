## 2024-05-24 - AI Portraits Harmony UI Translations
**Issue:** Hardcoded English strings found in `Source/HarmonyPatches.cs` for UI states like "Making alive...", "Veo Error", "Click ↻ to animate", "Painting...", "Error", "No portrait\nClick ↻ to generate".
**Learning:** These are text labels shown inside the portrait preview box, meaning they are frequently seen by players. Hardcoded strings severely limit non-English accessibility.
**Action:** Created `Languages/English/Keyed/UI.xml` with TranslationKeys (e.g. `AIPortraits.MakingAlive`) and replaced hardcoded strings with `"...".Translate()` in `HarmonyPatches.cs`.
