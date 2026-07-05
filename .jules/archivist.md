## YYYY-MM-DD - Moved Collection Null Checks to PostLoadInit

**Edge Case:**
`Scribe_Collections.Look` sets the target collection to null if the corresponding XML element is missing or empty in the save file (which happens during the `LoadingVars` phase).

**Action:**
Moved the null checks and dictionary re-initializations (e.g., `activePortraits`, `pawnFraming`, etc.) inside an `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block after the `Scribe_Collections.Look` calls in `AIPortraitsSettings.ExposeData()` to prevent null reference errors.
