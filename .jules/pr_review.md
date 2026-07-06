## PR Review

This PR introduces substantial changes addressing performance and bug fixes across the RimWorld AI Portraits mod codebase, notably memory leaks, JSON extraction optimization, and proper resource destruction.

### Review Details:
*   **Memory Leaks:** Investigated changes related to texture destruction on reload. The changes correctly manage texture lifecycles.
*   **Struct Dictionary Keys:** Adopted using structs as dictionary keys instead of string concatenation, which aligns with memory allocation optimization strategies reducing garbage collection pressure.
*   **Hover states:** Addressed missing hover states on Custom UI Elements utilizing `Widgets.ButtonInvisible` checking `Mouse.IsOver(rect)` for better discoverability.

**Conclusion:** The changes appear correct, well-structured, and resolve the intended issues. The PR is approved.
