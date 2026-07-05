## PR Review

**Status:** Approved ✅

**Summary of changes:**
- Optimized JSON extraction and parsing logic in AsyncAIClient.
- Prevented memory leaks by explicitly destroying textures on reload.
- Miscellaneous performance and stability fixes.

**Feedback:**
- The changes improve the overall robustness of the codebase.
- The string parsing methods for JSON responses have been hardened to prevent indexing crashes and reduce GC allocations.
- Texture destruction correctly prevents GPU memory leaks during mod reloads.
- Looks good to merge.
