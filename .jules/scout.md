## 2026-05-24 - [Humanoid Alien Races and Facial Animation compatibility]
**Vulnerability:** The mod assumes human xenotypes by default or relies on `pawn.genes.Xenotype.label` which does not support Humanoid Alien Races mod. Mod logic could break without proper cross-mod defensive checks.
**Learning:** Checking for external mods using `ModLister.GetActiveModWithIdentifier` ensures the AI mod doesn't crash when interacting with custom alien frameworks.
**Prevention:** Adding `ModLister.GetActiveModWithIdentifier("erdelf.HumanoidAlienRaces")` check to dynamically detect if HAR is active and pull `pawn.def.label` instead of defaulting to human or standard Biotech genes. Also added defensive check for `Nals.FacialAnimation`.
