## 2025-01-01 - Resolve silent catch blocks in PawnStateExtractor
**Observation:** Found multiple silent `catch(Exception) { }` blocks in `PawnStateExtractor.cs`.
**Action:** Replaced them with `catch (Exception ex)` and injected developer warnings guarded by `if (Prefs.DevMode)` to preserve context during development without spamming end users.
