## Archivist Journal
## 2026-06-04 - Move Dictionary Null Checks to PostLoadInit
**Action:** Moved dictionary null checks inside the `LoadSaveMode.PostLoadInit` block.
**Learning:** Scribe systems in RimWorld might instantiate or fail to instantiate dictionaries depending on load mode. Initializing fallback structures inside `PostLoadInit` guarantees safety and avoids overwriting loaded data incorrectly.
