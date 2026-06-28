## YYYY-MM-DD - Scribe_Collections Initialization Safety
**Observation:** In `ModSettings.cs`, multiple dictionary collections used in `Scribe_Collections.Look` were having their null fallback checks executed unconditionally outside the `PostLoadInit` block.
**Action:** Moved the null instantiations inside `if (Scribe.mode == LoadSaveMode.PostLoadInit)`.
**Reasoning:** If collections are instantiated unconditionally during all modes, they might be improperly reset or instantiated early, whereas `PostLoadInit` is the designated mode to correctly initialize any variables that were left unpopulated (e.g. missing XML nodes) after the `LoadingVars` cycle.
