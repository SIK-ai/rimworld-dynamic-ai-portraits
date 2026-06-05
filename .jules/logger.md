
## 2026-06-05 - Log hygiene
**Action:** Wrapped all unconditional `Log.Message` calls in `if (Prefs.DevMode)` to prevent log spam in production.
**Learning:** It is crucial to check for `Prefs.DevMode` before logging messages, preventing production logs from becoming cluttered and hiding real errors.
