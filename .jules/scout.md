## 2026-06-18 - Defensive check for Humanoid Alien Races
**Observation:** The PawnStateExtractor.cs currently only checks `pawn.genes` to set xenotypes. Players running RimWorld with "Humanoid Alien Races" (erdelf.HumanoidAlienRaces) may have alien pawns that aren't properly captured without checking their race def.
**Action:** Added a `ModLister.GetActiveModWithIdentifier("erdelf.HumanoidAlienRaces")` check inside the Xenotype setting block to fallback to the `pawn.def.label` if the pawn's race is not human.
**Learning:** Checking for external mods using `ModLister` avoids hard dependencies while gracefully handling missing defs or classes.
