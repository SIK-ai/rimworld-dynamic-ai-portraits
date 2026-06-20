## PR Review

**Status:** Approved ✅

**Summary of changes:**
- Optimized JSON extraction and parsing logic.
- Prevented memory leaks by explicitly destroying textures on reload.
- Miscellaneous performance and stability fixes in the client code.

**Feedback:**
- The changes improve the overall robustness of the `AsyncAIClient` class.
- The `ExtractGeminiText` has been hardened to prevent indexing crashes.
- The Veo operations handle errors correctly and no longer leak sensitive data.
- Looks good to merge.
