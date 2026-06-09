## 2026-06-09 - Safe Dictionary Instantiation
**Action:** Moved dictionary null checks and instantiations to LoadSaveMode.PostLoadInit in ModSettings.cs.
**Learning:** Scribe_Collections.Look sets a collection to null if the XML node is missing during loading. If instantiating fallbacks outside of PostLoadInit, collections might be instantiated and overwritten improperly in Save mode.
