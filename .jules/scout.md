## 2024-05-24 - Humanoid Alien Races Compatibility
**Observation:** `PawnStateExtractor` assumes non-human pawns get their xenotype from Biotech's `pawn.genes.Xenotype`. Pawns from "Humanoid Alien Races" (HAR) may lack Biotech genes entirely but have custom `defName`s (not "Human"). Additionally, `pawn.genes.GenesListForReading` could be null for edge-case modded pawns or incomplete generations, leading to a `NullReferenceException` in the `foreach` loop.
**Action:**
- Used `ModLister.GetActiveModWithIdentifier("erdelf.HumanoidAlienRaces")` to check for HAR. If active and `pawn.def.defName` is not "Human", we assign the alien race label to `s.xenotype`.
- Added a defensive null check for `pawn.genes.GenesListForReading != null` before iterating through genes.
**Learning:** Always defend against `null` lists in modded collections (like `GenesListForReading`), and integrate `ModLister` checks to elegantly support massive overhauls like HAR without hard dependencies.
