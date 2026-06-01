## 2024-05-25 - [Log hygiene]
**Action:** Investigating unconditional Log.Message calls in `Source/AsyncAIClient.cs`. Will wrap them in `if (Prefs.DevMode)` to clean up logs and adhere to the boundaries.
**Learning:** `Log.Message` shouldn't be unconditionally called in production. Need to check for `Prefs.DevMode` first.
