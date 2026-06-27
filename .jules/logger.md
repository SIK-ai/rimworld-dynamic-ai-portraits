## 2024-05-19 - Log Hygiene
**Issue:** Unconditional debug logs (`Log.Message`) spamming the console, and empty `catch` blocks silently swallowing exceptions.
**Learning:** Found several unconditional `Log.Message` calls in `AsyncAIClient.cs`, `CacheManager.cs`, and `StoryEngine` classes. Also found empty `catch { }` blocks in `UI_AIPortraitCard.cs`, `VideoMatteProcessor.cs`, `PawnStateExtractor.cs`, and `DebugLog.cs`.
**Action:** Wrapped unconditional `Log.Message` calls with `if (Prefs.DevMode)`. Filled empty `catch { }` and `catch (Exception) { }` blocks with `if (Verse.Prefs.DevMode) Verse.Log.Warning(...)` to report ignored exceptions gracefully without breaking functionality.
