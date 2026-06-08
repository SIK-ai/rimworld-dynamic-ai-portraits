## 2026-06-08 - Moved dictionary fallbacks to PostLoadInit
**Action:** Moved dictionary fallbacks in ModSettings.ExposeData into the PostLoadInit block.
**Learning:** Scribe_Collections.Look sets missing collection references to null during Loading. Checking for null and instantiating a fallback collection directly inside ExposeData will overwrite actively populated collections during Saving. It must be inside PostLoadInit.
