## YYYY-MM-DD - Scribe_Collections XML Parsing Quirk
**Learning:** In RimWorld modding, `Scribe_Collections.Look` sets the target collection to null if the corresponding XML element is missing or empty in the save file (which happens during the `LoadingVars` phase).
**Action:** Always perform null checks and re-initialize these collections inside an `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block after the Scribe calls to prevent null reference errors.
