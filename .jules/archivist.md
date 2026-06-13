## 2026-06-13 - Scribe Collections Null Checks in PostLoadInit
**Action:** Moved dictionary null initializations inside the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block in `ModSettings.cs`.
**Learning:** `Scribe_Collections.Look` can assign `null` to collections if they are not present in the save file. Checking and re-initializing them outside of the `PostLoadInit` mode can lead to state issues, so explicitly re-initializing null collections inside `PostLoadInit` prevents NullReferenceExceptions during loading.
