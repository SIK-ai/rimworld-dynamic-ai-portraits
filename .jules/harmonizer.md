## 2026-06-14 - Wrap headgear Prefix in try-catch fallback
**Observation:** The Prefix in Patch_PawnRenderNode_Apparel_AppendRequests was returning false without a try-catch, risking a compatibility break if it crashed.
**Action:** Wrapped the Prefix logic in a try-catch block that catches exceptions and safely falls back to returning true.
