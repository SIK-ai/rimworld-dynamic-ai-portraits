## 2026-06-19 - [Log hygiene]
**Observation:** Unconditional `Log.Message` calls for prompt generation spam the console.
**Action:** Wrapped prompt `Log.Message` calls in `if (Prefs.DevMode)` in `UI_AIPortraitCard.cs`.
**Learning:** Frequent debug text should be gated behind `Prefs.DevMode` to avoid cluttering player logs.
