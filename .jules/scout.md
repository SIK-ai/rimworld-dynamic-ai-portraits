## 2026-06-07 - Humanoid Alien Races (HAR) Compatibility Check
**Action:** Added a defensive compatibility check in `PawnStateExtractor.cs` for `Humanoid Alien Races` to read alien race labels instead of defaulting to `human` for their xenotype.
**Learning:** HAR uses a custom type `ThingDef_AlienRace` inheriting from `ThingDef`. Using `pawn.def.GetType().Name == "ThingDef_AlienRace"` handles this safely via reflection.
