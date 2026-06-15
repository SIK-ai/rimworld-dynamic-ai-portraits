## 2026-06-15 - Wrap Log.Message in Prefs.DevMode

**Observation:** Found numerous unconditional `Log.Message` statements spamming the production log, mostly in `AsyncAIClient.cs`, `UI_AIPortraitCard.cs`, and `VideoMatteProcessor.cs`.
**Action:** Wrapped 30 instances of `Log.Message` across multiple files with `if (Verse.Prefs.DevMode)` to ensure they only output during debug sessions, leaving the initialization log in `ModController.cs` intact as a heartbeat.
