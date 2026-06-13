## 2026-06-13 - Wrap Log.Message in Prefs.DevMode
**Observation:** Numerous `Log.Message` calls were unconditional, running even in standard user play, leading to potential log spam and hiding real errors.
**Action:** Wrapped all unconditional `Log.Message` calls in the `Source/` and `Source/StoryEngine/` directories with `if (Prefs.DevMode)` to ensure they only appear for developers or when DevMode is explicitly enabled.
