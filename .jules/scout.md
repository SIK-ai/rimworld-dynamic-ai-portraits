## $(date +%Y-%m-%d) - [Compatibility safety]
**Observation:** Hard accesses to `pawn.style`, `pawn.genes`, `pawn.ideo`, and `pawn.royalty` in `PawnStateExtractor.cs` would crash the extractor if the corresponding DLCs (Ideology, Biotech, Royalty, Anomaly) were inactive.
**Action:** Guarded all DLC-specific code paths using `ModLister.GetActiveModWithIdentifier` to cleanly return generic states or safely skip blocks if the DLC is disabled.
