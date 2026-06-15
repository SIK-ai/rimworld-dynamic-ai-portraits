## 2026-06-15 - Cross-mod Safety for HAR and Royalty
**Observation:** Found potential issues where HAR alien races are hardcoded as "human" if Biotech genes aren't present, and Royalty Defs are accessed without verifying the DLC's active state.
**Action:** Injected `ModLister.GetActiveModWithIdentifier` to safely identify HAR alien races and secure the Royalty parsing block, including defensive null checks for `HediffDefOf.PsychicAmplifier`.
