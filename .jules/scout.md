## 2026-06-13 - Prevent TypeInitializationException with DLC Defs
**Action:** Replaced direct access to `HediffDefOf.PsychicAmplifier` with a safe check using `ModLister.GetActiveModWithIdentifier("Ludeon.RimWorld.Royalty")` and `DefDatabase<HediffDef>.GetNamedSilentFail("PsychicAmplifier")`.
**Learning:** Directly accessing DLC-specific `DefOf` properties can cause a `TypeInitializationException` at class load if the DLC is inactive. Always dynamically resolve them.
