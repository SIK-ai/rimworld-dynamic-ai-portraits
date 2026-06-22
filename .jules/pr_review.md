# PR Review

**Status:** Approved ✅

**Summary:**
This PR successfully implements optimizations to reduce Garbage Collection (GC) allocations, and prevents memory leaks with explicit resource cleanup.

**Key Improvements:**
- **GC Optimization:** Reduced per-frame string allocation pressure by using the lightweight `PawnFramingKey` struct in dictionary lookups (in `UI_AIPortraitCard.cs`).
- **Memory Leak Prevention:** Explicitly destroyed obsolete `Texture2D` instances using `UnityEngine.Object.Destroy()` during cache reloads or replacements, preventing unmanaged VRAM buildup.
