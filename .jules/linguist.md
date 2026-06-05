## 2026-06-05 - HarmonyPatches Localization Update
**Action:** Extracted hardcoded UI strings in HarmonyPatches.cs to Languages/English/Keyed/AIPortraits_Keys.xml and replaced them with cached `.Translate()` and formatted translate calls.
**Learning:** Learned to lazily cache `.Translate()` calls for UI strings in hot loops like OnGUI/Window drawing, to avoid performance overhead, and convert Unicode escapes like `\u21bb` to XML entities like `&#x21BB;`.
