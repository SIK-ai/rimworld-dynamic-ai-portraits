## 2026-06-11 - Try-Catch in Destructive Prefix
**Observation:** Found a Prefix returning false without error handling.
**Learning:** A destructive Harmony Prefix using return false; must be wrapped in a try...catch block that returns true as a fallback to ensure compatibility.
**Action:** Added try-catch around return false; in Patch_PawnRenderNode_Apparel_AppendRequests.Prefix.
