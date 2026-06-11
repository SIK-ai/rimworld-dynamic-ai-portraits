## 2026-06-11 - Prevent TypeInitializationException by dynamically loading Royalty DefOf
**Action:** Replaced direct access to `HediffDefOf.PsychicAmplifier` with a `ModLister` check and `DefDatabase` dynamic lookup in `PawnStateExtractor.cs`.
**Learning:** Accessing DLC-specific `DefOf` properties directly can cause a `TypeInitializationException` at class load if the DLC is missing. Always use dynamic lookups combined with mod presence checks.
