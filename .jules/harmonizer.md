## 2026-06-22 - Convert destructive Prefix to Postfix in AppendRequests
**Observation:** `Patch_PawnRenderNode_Apparel_AppendRequests` used a destructive Prefix (`return false;`) which can cause compatibility issues by skipping the original method entirely.
**Action:** Converted the patch to a Prefix + Postfix combo that captures the collection's initial count in `__state` and removes only the appended items in the Postfix if the condition is met, safely guarding everything in `try/catch`.
**Learning:** Using `__state` to track list counts before method execution is a powerful non-destructive alternative to skipping the method execution entirely, ensuring better compatibility with other mods.
