## 2026-06-12 - PostLoadInit Collection Null Safety
**Action:** Moved Dictionary null checks in `ModSettings.cs` from outside to inside the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block.
**Learning:** `Scribe_Collections.Look` can assign `null` to a collection if it is not present in the save file. Null checks for these collections must be explicitly placed inside the `PostLoadInit` phase of `ExposeData()` to safely catch and re-initialize them before gameplay resumes, preventing NullReferenceExceptions.
