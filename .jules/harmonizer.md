## 2024-05-14 - Defensive Error Catching in Patches
**Vulnerability:** Lack of error boundaries in `Patch_Window_PostClose` and `Patch_PawnRenderNode_Apparel_AppendRequests` could crash the rendering thread or window UI if an exception occurred.
**Learning:** Prefix patches with `return false;` are required for intended skip logic, but failing to wrap them in try/catch blocks violates defensive coding principles.
**Prevention:** Added `try/catch` with `Log.WarningOnce` using unique keys (592813, 837462) to ensure fail-silent compatibility instead of crashing.
