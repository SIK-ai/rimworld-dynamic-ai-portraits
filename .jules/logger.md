## 2026-06-10 - Wrap unconditional Log.Message in Prefs.DevMode
**Action:** Wrapped unconditional `Log.Message` calls in `Source/AsyncAIClient.cs` with `if (Prefs.DevMode)`.
**Learning:** Verified that `Log.Message` calls within `AsyncAIClient.cs` are properly gated behind `Prefs.DevMode` to reduce console spam for standard users.
