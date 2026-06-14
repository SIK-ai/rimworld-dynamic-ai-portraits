## 2026-06-14 - Translate HarmonyPatches.cs UI strings
**Observation:** Hardcoded UI strings were found in `Source/HarmonyPatches.cs` in the `Patch_MainTabWindow_Inspect_ExtraOnGUI` patch where `Widgets.Label` draws the overlay.
**Action:** Created `Languages/English/Keyed/AIPortraits_Keys.xml` and extracted 6 UI strings into it, safely handling newline and unicode characters using XML entities. Updated `Source/HarmonyPatches.cs` to use `.Translate()` for these UI strings.
