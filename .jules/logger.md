## 2026-06-16 - [Story Engine Log Hygiene]
**Observation:** Found unconditional `Log.Message` calls and repetitive error/warning logs in `StoryOrchestrator.cs`, `StoryArtDirector.cs`, and `StoryLogTracker.cs`.
**Action:** Wrapped the debug/information messages in `if (Prefs.DevMode)` and updated `Log.Error`/`Log.Warning` calls in continuous or repetitive routines to `Log.ErrorOnce`/`Log.WarningOnce`.
