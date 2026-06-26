## YYYY-MM-DD - CacheManager.cs Log Hygiene
**Action:** Wrapped unconditional `Log.Message` calls in `Source/CacheManager.cs` with `if (Prefs.DevMode)`.
**Reason:** Prevent log spam in production code, adhering to the Logger philosophy of keeping logs clean.
