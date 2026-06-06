## 2026-06-06 - Extracting portrait status messages to Keyed XML
**Action:** Replaced hardcoded strings ("Making alive...", "\u2716 Veo Error", "Click \u21bb to animate", "Painting...", "\u2716 Error", "No portrait\nClick \u21BB to generate") in `Source/HarmonyPatches.cs` with `.Translate()` calls referencing `Languages/English/Keyed/DynamicAIPortraits.xml`.
**Learning:** Verified standard Keyed language setup. Used XML entities for C#-style unicode characters to prevent broken UI text, and supported string formatting for dynamic errors.
