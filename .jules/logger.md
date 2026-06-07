## $(date +%Y-%m-%d) - Wrap Debug Logs in DevMode

**Action:** Looked for unconditional `Log.Message` calls across the codebase, particularly in `AsyncAIClient.cs`, `VideoMatteProcessor.cs`, `CacheManager.cs`, `UI_AIPortraitCard.cs`, etc. Wrote a python script to prepend `if (Prefs.DevMode)` to all these `Log.Message` calls to avoid log spam in production. Verified syntax using `mcs --parse`.

**Learning:** Successfully sanitized a bunch of telemetry outputs, ensuring that normal players do not see debug log spam. Used an automated python script to insert `if (Prefs.DevMode) ` to lines with `Log.Message` if they didn't already have it.
