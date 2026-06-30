## 2025-01-01 - [Missing PostLoadInit Null Checks]
**Vulnerability:** Scribe_Collections.Look can leave dictionaries null during `LoadingVars` if keys are missing. Null checks were done unconditionally outside the PostLoadInit block.
**Learning:** Always check and reinitialize null collections specifically inside `LoadSaveMode.PostLoadInit` to ensure safe fallbacks when loading save data missing those collections.
**Prevention:** Wrapped dictionary null checks in `Source/ModSettings.cs` with `if (Scribe.mode == LoadSaveMode.PostLoadInit)`.
