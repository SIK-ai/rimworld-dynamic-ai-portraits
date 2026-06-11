## 2026-06-11 - Wrap unconditionally logged messages in DevMode and fix silent catches
**Action:** Wrapped all Log.Message, Log.Warning, and Log.Error in if (Prefs.DevMode) via sed to sanitize error states. Replaced per-frame warnings with Log.WarningOnce. Updated silent catch blocks in PawnStateExtractor to emit meaningful DevMode warnings.
**Learning:** Systematically replacing all logs via sed regex ensures uniform compliance across the codebase while eliminating log spam for normal users.
