## 2024-05-24 - Patch compatibility safety
**Vulnerability:** A `return false;` in the `Prefix` of `PawnRenderNode_Apparel.AppendRequests` destructively skips execution for other mods patching the same method.
**Learning:** Returning `false` in a Harmony Prefix prevents the original method AND subsequent prefixes from running, which is a major compatibility break. A Transpiler that skips method logic but preserves the return statement and patch chain is much safer.
**Prevention:** Convert destructive `return false;` Prefixes into Transpilers that inject a conditional early-exit branch directly in IL, preserving compatibility.
