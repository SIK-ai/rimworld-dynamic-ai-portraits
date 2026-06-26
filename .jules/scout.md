## 2024-05-24 - Pawn.genes.GenesListForReading NullReferenceException
**Observation:** Iterating over `pawn.genes.GenesListForReading` without null checking can cause exceptions for edge-case modded pawns (e.g. HAR races).
**Action:** Added null checks to `pawn.genes.GenesListForReading` to gracefully handle Humanoid Alien Races pawns that don't correctly initialize the Biotech gene list.
