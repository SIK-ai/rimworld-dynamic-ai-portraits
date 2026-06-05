## 2026-06-05 - Add defensive try-catch to Harmony Prefix
**Action:** Added a `try...catch` block to the `Patch_PawnRenderNode_Apparel_AppendRequests` Harmony Prefix, returning `true` as a fallback on exception.
**Learning:** A failing Harmony Prefix can crash the entire method chain. Always catch exceptions in Prefixes and fallback to `true` to allow the original method (and other mods) to execute gracefully.
