## YYYY-MM-DD - Log hygiene
**Vulnerability:** Found unconditional `Log.Message` calls and silent `catch` blocks swallowing exceptions without logging.
**Learning:** Unconditional logging of standard state and API calls spams the production console. Silent `catch { }` blocks swallow exceptions which makes debugging complex issues incredibly difficult.
**Prevention:** Wrapped all `Log.Message` calls with `if (Verse.Prefs.DevMode)`. Added `Verse.Log.Warning` outputs (guarded by `Verse.Prefs.DevMode`) to all silent catch blocks to surface swallowed exceptions during development.
