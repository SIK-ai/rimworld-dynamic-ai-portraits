## 2026-06-12 - Defensive Prefix Fallback
**Action:** Wrapped the destructive Prefix in Patch_PawnRenderNode_Apparel_AppendRequests with a try-catch block.
**Learning:** Returning false in a Prefix is a compatibility risk. Always wrap logic in try-catch and return true as a fallback to ensure core game loops don't break on unhandled exceptions.
