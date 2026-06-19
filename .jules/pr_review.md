## PR Review: perf/fix: optimize JSON extraction, prevent memory leaks, and destroy textures on reload

**Status:** Approved ✅

**Summary of Changes:**
- Optimized JSON extraction in `StoryArtDirector.cs` by removing the heavy regex allocation and instead doing manual loop parsing, replacing multiple `MatchCollection` allocations with a single `StringBuilder`.
- Prevented memory leaks in `UI_AIPortraitCard.cs` by adding a `ClearAllCaches()` method which properly calls `UnityEngine.Object.Destroy(kvp.Value)` on all loaded `Texture2D` instances before clearing the dict, whereas previously it only cleared string/state collections without destroying the native unity textures.
- Made `GetLLMApiKey` in `AsyncAIClient.cs` `public`.
- Updated documentation `README.md` and `DEVELOPER.md`. Added a new Korean usage guide `사용방법.md`.
- Added missing DLLs and prebuilt ONNX models to git history (which explains the large line count addition).

**Review:**
The code optimizations correctly identify GC allocation pain points (Regex in hot/frequent text parsing) and properly address Unity native memory leakage by explicitly destroying `Texture2D`s when world IDs change. The manual JSON parser is memory efficient. Documentation is thoroughly updated.

Approved!
