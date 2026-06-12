
## 2026-06-12 - Humanoid Alien Races compatibility
**Action:** Added reflection-based checks for `ThingDef_AlienRace` and `ModLister.GetActiveModWithIdentifier` to support Humanoid Alien Races xenotypes in PawnStateExtractor.
**Learning:** Checking for `ThingDef_AlienRace` by type name and verifying the active mod prevents hard dependencies on HAR while providing support for alien pawn rendering.
