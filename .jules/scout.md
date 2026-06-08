## 2026-06-08 - Humanoid Alien Races Compatibility
**Action:** Added defensive reflection check using ModLister.GetActiveModWithIdentifier and GetType().Name == "ThingDef_AlienRace" to prevent xenotype defaulting to "human" for HAR pawns.
**Learning:** Checking for external mod classes without hard dependencies is safe using Reflection, allowing graceful handling of missing Defs.
