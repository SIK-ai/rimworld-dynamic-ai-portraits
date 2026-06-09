## 2026-06-09 - Log Hygiene Cleanup
**Action:** Wrapped all unconditional Log.Message calls in if (Prefs.DevMode) and added meaningful log context to silent catch(Exception) blocks using if (Prefs.DevMode) Log.Warning.
**Learning:** Found several unconditional logs that could spam the console on startup or background events, and some silent exception handlers that hid potential issues. Properly wrapped them to only show when DevMode is active.
