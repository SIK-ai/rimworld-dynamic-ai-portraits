## YYYY-MM-DD - Extracted UI Strings
**Action:** Replaced hardcoded strings ("Making alive...", "Painting...", "Click ↻ to animate", "No portrait\nClick ↻ to generate") in `Source/HarmonyPatches.cs` with `.Translate()` calls and added them to `Languages/English/Keyed/English.xml`.

**Action:** Also extracted "Error" and "Veo Error" fallback strings in `Source/HarmonyPatches.cs` into `Languages/English/Keyed/English.xml` with `.Translate()`.
