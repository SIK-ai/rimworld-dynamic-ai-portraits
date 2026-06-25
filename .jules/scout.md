## 2025-05-24 - Handle Humanoid Alien Races compatibility and missing GenesListForReading

**Observation:** `pawn.genes` checking xenotypes doesn't account for "Humanoid Alien Races", and simply defaults to "human" if `genes` is null or `Xenotype` is null, which ignores the actual species of the alien. Additionally, `pawn.genes.GenesListForReading` could be null, which is not gracefully handled in `PawnStateExtractor.cs` and would lead to NullReferenceException.

**Action:** Added conditional logic using `Verse.ModLister.GetActiveModWithIdentifier("erdelf.HumanoidAlienRaces")` to detect if the Humanoid Alien Races mod is active, and if so, check the `pawn.def.label` for the actual race name instead of defaulting to "human". Added a null check for `pawn.genes.GenesListForReading` to gracefully handle cases where it might be null.
