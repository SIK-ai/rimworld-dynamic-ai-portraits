## 2024-05-24 - Convert destructive prefix to safe postfix
**Conflict:** Prefix returning false in PawnRenderNode_Apparel.AppendRequests causes compatibility issues.
**Learning:** Use a Prefix/Postfix combo with `__state` and `object[] __args` to record list size and safely truncate appended requests instead of aborting the method execution entirely.
## 2024-05-24 - Convert prefix/postfix rollback to performant transpiler
**Conflict:** Using `object[] __args` in a high-frequency method causes massive GC allocation.
**Learning:** Replaced the rollback approach with a Transpiler that safely injects an early return using IL manipulation, completely avoiding `__args` boxing and improving performance. Implemented proper `try/catch` blocks in the Transpiler and helper method.
