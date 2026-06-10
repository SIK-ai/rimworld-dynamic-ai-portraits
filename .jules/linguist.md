## 2026-06-10 - Translate HarmonyPatches Veo Strings
**Action:** Replaced hardcoded UI strings in Source/HarmonyPatches.cs (Making alive..., Veo Error, Click \u21bb to animate, Painting..., No portrait) with `.Translate()` equivalents via static caching. Added translated keys to Languages/English/Keyed/English.xml.
**Learning:** In hot loops like `OnGUI`, translations must be cached lazily instead of calling `.Translate()` directly every frame, improving UI performance.
