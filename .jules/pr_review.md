## PR Review: perf/fix: optimize JSON extraction, prevent memory leaks, and destroy textures on reload
**Status:** Approved ✅

**Context:**
Commit `3d40448` ("perf/fix: optimize JSON extraction, prevent memory leaks, and destroy textures on reload") introduces significant performance optimizations and fixes memory leaks in the AI Portraits mod.

**Review:**
- JSON Extraction: Implemented manual JSON parsing `ExtractArrayFirstString` to avoid allocating intermediate JSON objects, significantly improving extraction efficiency.
- Memory Management:
  - CacheManager: Uses structured directories, sanitizes filenames, and supports cross-platform directory commands.
  - UI_AIPortraitCard: Implemented `UnityEngine.Object.Destroy()` during `ClearAllCaches()` to release VRAM and prevent memory leaks. Also implements local dictionaries (`activeKeyCache`, `knownMissingFiles`) to optimize hot paths.
- Compatibility & C# 5 Syntax: The implementation relies on manual parsing over modern syntaxes (`?.`, pattern matching) to maintain backwards compatibility, reflecting RimWorld's C# 5 compiler environment constraints.

Overall, the fixes handle JSON efficiently, prevent texture-based VRAM leaks with active lifecycle management, and address file system safety. The PR is approved.
