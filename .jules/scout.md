## YYYY-MM-DD - Scout: Added HAR gene null-safety
**Observation:** pawn.genes.GenesListForReading can be null for modded pawns (like those from Humanoid Alien Races).
**Action:** Added defensive null check for pawn.genes.GenesListForReading in Source/PawnStateExtractor.cs before iterating to extract gene details.
