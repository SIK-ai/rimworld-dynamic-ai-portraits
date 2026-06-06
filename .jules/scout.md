
## 2026-06-06 - Humanoid Alien Races Compatibility Safety
**Action:** Added defensive cross-mod checks in `PawnStateExtractor.cs` to gracefully extract custom race names for Humanoid Alien Races (HAR) using `ModLister.GetActiveModWithIdentifier("erdelf.HumanoidAlienRaces")` and safe reflection.
**Learning:** External mod classes like `ThingDef_AlienRace` must never be strongly typed without conditional compilation. Using reflection (`.GetType().Name`) alongside a `ModLister` check safely handles missing definitions and prevents load-time crashes.
