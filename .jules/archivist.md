## 2025-02-14 - Enforce PostLoadInit for null checks
**Observation:** Scribe collection null-checks were unconditionally executed outside the `PostLoadInit` block.
**Action:** Moved dictionary null checks inside `if (Scribe.mode == LoadSaveMode.PostLoadInit)`.
**Learning:** Collection instantiation fallbacks should be performed during `PostLoadInit` to ensure they only run after loading completes, rather than during every save/load operation.
