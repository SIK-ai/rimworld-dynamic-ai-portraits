## YYYY-MM-DD - [Humanoid Alien Races Default Fallback]
**Vulnerability:** The `PawnStateExtractor` assumes all non-Biotech/non-Xenotype pawns are inherently "human". When using mods like Humanoid Alien Races (HAR), alien pawns are erroneously prompted to the AI as humans.
**Learning:** Always use `ModLister.GetActiveModWithIdentifier` to conditionally override core mechanical assumptions (such as the default race) when a significant framework mod is detected.
**Prevention:** Instead of hardcoding "human", defensively check if HAR is active and use the pawn's `def.label` if they are not of the `Human` ThingDef.
