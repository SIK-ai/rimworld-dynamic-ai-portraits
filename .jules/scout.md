## $(date +%Y-%m-%d) - Added Alien Races compatibility

**Action:** Checked for `erdelf.HumanoidAlienRaces` using `ModLister.GetActiveModWithIdentifier` and used `pawn.def.GetType().Name == "ThingDef_AlienRace"` to extract the alien race label for `xenotype`. Added defensive checks so it gracefully falls back to genes/human logic.
**Learning:** Checking active mod and using Reflection/GetType is crucial for soft dependencies on external mods like HAR.
