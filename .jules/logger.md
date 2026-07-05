## 2024-05-24 - Sanitized Error States & Wrapped Logs
**Vulnerability:** Widespread unconditional `Log.Message` usage spams the user log, hiding actual errors.
**Learning:** Unity/RimWorld exceptions should be logged (typically via `Log.WarningOnce`) to identify failures but gracefully handled so they don't break the game state. Logging should be restricted to Developer Mode unless it's critical.
**Action:** Wrapped all non-critical `Log.Message` statements in `if (Prefs.DevMode)`.
