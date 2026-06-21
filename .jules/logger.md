## YYYY-MM-DD - [PawnStateExtractor Logs Fix]
**Observation:** Found several unconditional `Log.Warning` calls inside `catch` blocks and completely silent `catch (Exception) { }` blocks in `Source/PawnStateExtractor.cs`.
**Action:** Wrapped unconditional warnings with `if (Prefs.DevMode)`. Converted silent catch blocks to capture `Exception ex` and log warning if `Prefs.DevMode`.
**Learning:** Silent catches can hide useful info during development, while unconditional warnings can spam end users. Using `if (Prefs.DevMode)` strikes a balance.
