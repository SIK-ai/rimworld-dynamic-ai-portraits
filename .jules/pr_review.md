# PR Review

**Status:** Approved ✅

**Summary:**
The PR fixes multiple issues with the `AIPortraits` mod including:
- Optimizing JSON extraction. Specifically, it uses `StringBuilder` rather than naive string concatenation when constructing JSON payloads in `AsyncAIClient.cs`, which avoids excess GC allocation.
- Preventing memory leaks by manually calling `UnityEngine.Object.Destroy(prev)` in `UI_AIPortraitCard.cs` when regenerating textures to prevent old textures from piling up in VRAM.
- Added code to handle background-removed videos and aspect ratios.
- Fixed an issue where regenerating portraits would leave dangling cached entries by clearing `lockedCacheKey` alongside the normal texture removal.

**Code Review Notes:**
- The new `StringBuilder`-based JSON creation replaces string interpolation, drastically reducing the number of strings generated.
- Proper manual memory management `UnityEngine.Object.Destroy` is implemented when dropping textures, ensuring Unity reclaims VRAM properly.
- Null checks for the previous textures are correctly implemented.
- No immediate problems found.

This LGTM.
