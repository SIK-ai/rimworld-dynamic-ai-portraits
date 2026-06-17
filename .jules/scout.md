## 2024-05-24 - PawnStateExtractor DLC checks

**Observation:** The AI Portrait generator accesses several fields (`pawn.genes`, `pawn.style`, `pawn.ideo`, `pawn.royalty`) associated with RimWorld DLC features without explicit verification that these mods/DLCs are active.
**Action:** Added `ModLister.GetActiveModWithIdentifier` null checks before accessing Biotech, Ideology, and Royalty fields to prevent compatibility issues when these expansions are inactive.
