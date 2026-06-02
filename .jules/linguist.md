## 2024-12-05 - HarmonyPatches localization
**Action:** Replaced 6 hardcoded strings in HarmonyPatches.cs with `Translate()` and added them to `Languages/English/Keyed/DynamicAIPortraits_Keys.xml`. The strings were related to UI states in portrait/video generation.
**Learning:** Remember to handle unicode escapes correctly (e.g. `\u2716` to `&#x2716;`) when putting them in Keyed XML, and ensure the `.Translate(arg)` properly handles fallback logic (`vError ?? "Veo Error"`).
