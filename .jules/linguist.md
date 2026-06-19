## 2026-06-19 - HarmonyPatches Localization
**Observation:** Found hardcoded strings in Widgets.Label in HarmonyPatches.cs.
**Action:** Moved strings to HarmonyPatches_Strings.xml and cached them with lazy-initialized static properties to avoid Translate() inside the tick loop.
**Learning:** Lazy initialization is preferred for caching translation strings in static fields because translations are not available at class load time.
