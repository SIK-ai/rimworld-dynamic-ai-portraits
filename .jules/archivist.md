## YYYY-MM-DD - Scribe Collection Nulls
**Vulnerability:** Collections scribed with Scribe_Collections.Look can be set to null if missing from the save file.
**Learning:** Always check for nulls during Scribe.mode == LoadSaveMode.PostLoadInit.
**Prevention:** Moved collection null checks into the PostLoadInit block to ensure they are properly initialized after loading.
