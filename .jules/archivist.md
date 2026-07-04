## YYYY-MM-DD - Moving Collection Null Checks to PostLoadInit

**Context:** Audited `ExposeData()` methods in the AI Portraits codebase.
**Finding:** In `ModSettings.cs`, `Scribe_Collections.Look` is used to serialize dictionaries (like `activePortraits`, `pawnFraming`, etc.). The null checks for these collections were placed directly after the `Scribe_Collections.Look` calls, but outside of any `Scribe.mode` check.
**Action:** Moved the null checks and re-initialization of collections into an `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block. This properly guards against RimWorld's `LoadingVars` phase which nulls out collections if the XML element is missing or empty.
