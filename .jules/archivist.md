## 2026-06-14 - [Dictionary initialization in ExposeData]
**Action:** Moved dictionary null checks into the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block.
**Learning:** To prevent null reference exceptions, always check for and re-initialize null collections explicitly inside the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block within `ExposeData()`.
