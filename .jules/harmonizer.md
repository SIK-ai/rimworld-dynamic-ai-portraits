## 2026-06-18 - [Harmony Prefix converted to Postfix]
**Observation:** `Patch_PawnRenderNode_Apparel_AppendRequests` was using a `Prefix` returning `false` to conditionally skip draw requests, which could break compatibility if other mods need to hook into it.
**Action:** Converted it to a `Postfix` that clears the `__result` instead.
**Learning:** Returning `false` in a `Prefix` stops execution for other patches. Modifying `__result` in a `Postfix` is a safer way to override behavior.
## 2026-06-18 - [Harmony Prefix to Postfix using __args]
**Observation:** `Patch_PawnRenderNode_Apparel_AppendRequests` was using a `Prefix` returning `false` to conditionally skip draw requests. Guessing parameter names or return types in a Postfix can cause fatal ArgumentExceptions.
**Action:** Converted it to a `Postfix` that utilizes the `object[] __args` parameter array to safely locate and clear the draw requests list.
**Learning:** When the exact signature of a target method is unknown, using the `object[] __args` array in a Harmony Postfix is a safe fallback strategy for intercepting and modifying passed arguments without causing runtime crashes.
## 2026-06-18 - [Harmony Postfix state capture]
**Observation:** Clearing a shared `List<PawnDrawRequest>` argument in a Postfix wiped out all previously accumulated rendering requests, breaking the pawn rendering pipeline.
**Action:** Implemented a non-destructive `Prefix` to capture the list's initial `Count` into `__state`, and a `Postfix` to only remove the newly appended elements using `RemoveRange`.
**Learning:** When intercepting shared/accumulating reference types (like lists), never call `.Clear()`. Use Harmony's `__state` passing to safely record the pre-execution state and revert only the modifications introduced by the target method.
