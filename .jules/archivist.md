## YYYY-MM-DD - ModSettings Scribe Collections Fix
**Save system fix:** Moved `Scribe_Collections` initialization into `Scribe.mode == LoadSaveMode.PostLoadInit` blocks to prevent them from remaining null if the XML node is missing.
