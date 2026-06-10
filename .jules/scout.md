## 2026-06-10 - Humanoid Alien Races Compatibility
**Action:** Added defensive checks using `ModLister.GetActiveModWithIdentifier("erdelf.HumanoidAlienRaces") != null` and reflection (`pawn.def.GetType().Name == "ThingDef_AlienRace"`) to properly identify alien pawn races in `PawnStateExtractor.cs`.
**Learning:** Checking mod status and using reflection on `pawn.def.GetType().Name` allows extracting HAR xenotypes without introducing hard assembly dependencies.
