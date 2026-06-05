## 2026-06-05 - [Compatibility safety] Added defensive checks for Humanoid Alien Races
**Action:** Added reflection-based checks for `erdelf.HumanoidAlienRaces` and `ThingDef_AlienRace` in `PawnStateExtractor.cs` to safely extract alien xenotype labels without hard dependencies.
**Learning:** When a pawn has no genes, its base race is safely resolved by defensively checking `pawn.def.GetType().Name` to prevent crashes when external HAR mods are installed.
